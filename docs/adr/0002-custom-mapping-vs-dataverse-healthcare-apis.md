# ADR 0002: Custom C# mapping instead of the Dataverse healthcare APIs

- Status: Accepted
- Date: 2026-12-19
- Scope: transformation of FHIR R4 resources into `msemr_*` Dataverse records

## Context

[ADR 0001](0001-fhir-service-as-clinical-source.md) decided that clinical data flows from the FHIR service
into Dataverse. Something has to turn a FHIR resource into Dataverse rows. Microsoft ships an accelerator
for exactly this, so the question is whether to use it or to write the transformation ourselves.

Scope for the first delivery (demo deadline 2027-01-05): **Patient, Practitioner and ServiceRequest only**.
The design must stay extensible to Encounter and Observation, but this is not a general-purpose FHIR engine.

### The Microsoft option: Dataverse healthcare APIs

Part of the Microsoft Cloud for Healthcare data integration toolkit:

- Custom API `msind_UpsertBundle` accepts a FHIR Bundle and upserts the mapped records into Dataverse.
  `msind_RetrieveBundle` does the reverse ([docs](https://learn.microsoft.com/industry/healthcare/business-applications/use-dataverse-healthcare-apis)).
- The transformation is driven by **entity maps** and **attribute maps** stored as Dataverse records,
  with JSONPath expressions per field. All maps ship disabled and are enabled one by one.
- Optional **writeback** of Dataverse changes to a FHIR endpoint, with Provenance resources.
- Together with a sample Logic App it is Microsoft's replacement for the retired Azure FHIR Sync Agent
  ([overview](https://learn.microsoft.com/industry/healthcare/business-applications/dataverse-healthcare-apis-overview)).
- Delivery model is changing: from 2026-10-01 new customers receive a downloadable source package instead of
  the Microsoft-managed solution, and support for the managed solution ends on 2027-12-31
  ([notice](https://learn.microsoft.com/industry/healthcare/business-applications/data-integration-toolkit-overview)).

## Options considered

| Criterion | A. Custom mapping in C# (Azure Function) | B. Dataverse healthcare APIs |
|---|---|---|
| Build effort for 3 resources | Higher: mapping, reference resolution and upsert are our code | Lower: enable maps, post bundles |
| Transparency | Every rule is code, reviewed in a PR and covered by unit tests | Rules are JSONPath in Dataverse records; behaviour visible through transaction logs |
| Validation | Our business rules run before anything reaches Dataverse; rejected input gets a clear reason | Map-level warnings and errors per record; business rules need extra plugins or a pre-processing step |
| Idempotency and ordering | Explicit: compare `meta.versionId`, resolve missing references from FHIR | Handled inside the API; referential integrity errors returned when a reference is missing |
| Field ownership (ADR 0001) | Enforced in code: FHIR-owned fields only | Controlled by enabling or disabling attribute maps |
| Testability | Unit tests with sample resources, no environment needed | Needs a Dataverse environment with the toolkit installed |
| Dependencies | Firely .NET SDK, Dataverse Web API | Toolkit solution installed and configured in the environment; changing delivery model |
| Maintenance | We own the code and every FHIR version change | Microsoft (or, with the source package, the customer or partner) owns the engine; maps need configuration |
| Fit with the Microsoft model | Writes the same OOTB `msemr_*` tables, so the Cloud for Healthcare apps still work | Native fit, including writeback and Provenance |
| Transferable skill | Mapping, identifiers, references, versioning and error handling apply to any EHR or platform | Specific to Microsoft for Healthcare |

## Decision

**Option A: custom mapping in a C# Azure Function** is implemented. Option B is analysed on paper only,
as the architectural reference point for this comparison (see *Sources and limits of this analysis*).

Reasons:

1. The goal of MediAssist is to demonstrate integration architecture: identifiers, references, validation,
   idempotency and error handling. Option B hides exactly these concerns.
2. Unit-testable rules matter in healthcare: a wrong mapping of `priority` or `status` changes clinical urgency.
3. Independence from the toolkit's changing delivery model and from the sandbox lifetime.

The code is structured so that it stays extensible without becoming an engine:

- one mapper class per FHIR resource type behind a common interface;
- a reference resolver that turns `Patient/123` into a Dataverse lookup and fetches the resource from FHIR
  when it is not in Dataverse yet;
- a single Dataverse writer that performs upserts on an alternate key built from the FHIR logical id.

Adding Encounter later means adding one mapper and its tests.

## Sources and limits of this analysis

- Option B was assessed from Microsoft Learn documentation read on 2026-12-19
  ([overview](https://learn.microsoft.com/industry/healthcare/business-applications/dataverse-healthcare-apis-overview),
  [usage](https://learn.microsoft.com/industry/healthcare/business-applications/use-dataverse-healthcare-apis),
  [toolkit](https://learn.microsoft.com/industry/healthcare/business-applications/data-integration-toolkit-overview)).
- Not verified hands-on: performance, the exact default attribute maps for ServiceRequest, how map errors surface in
  practice, and the content of the new downloadable source package. These rows of the comparison are based on documentation, not tests.
- To revisit after implementation: update this ADR with what option A actually cost to build and test.

## When option B would be the better choice

- A customer already runs the Microsoft Cloud for Healthcare apps and wants Microsoft-supported tooling.
- Many resource types are needed quickly and the default maps fit with configuration only.
- Writeback to the EHR is required: B already implements Provenance and loop prevention.
- The team is low-code and cannot maintain a C# integration service.

## Consequences

- We own the mapping code and its tests; every new resource type is development work, not configuration.
- The mapping is documented field by field in [data ownership and mapping](../mapping/data-ownership-and-mapping.md),
  which doubles as the specification for the unit tests.
- The integration needs its own identity in Dataverse (application user with a minimal role) and its own
  monitoring (Application Insights, dead-letter storage). These are covered by ADR 0004.
