# ADR 0001: The FHIR service is the clinical source of truth, Dataverse is the operational layer

- Status: Accepted
- Date: 2026-12-19
- Scope: MediAssist stage 2 (FHIR integration)

## Context

MediAssist stage 1 runs entirely in Dynamics 365 / Dataverse with the Microsoft Cloud for Healthcare
data model (`msemr_*` tables). Patients, practitioners and referrals are typed in by hand.

In a real hospital this data does not start in a CRM. It starts in the EHR (electronic health record),
and modern EHRs expose it through HL7 FHIR R4. A Healthcare solution on Power Platform must therefore
answer two questions before any code is written:

1. Which system is the **authority** for each kind of information?
2. Which data actually needs to be **copied** into Dataverse, and which can stay where it is?

Copying everything into Dataverse creates two sources of truth, duplicates protected health information (PHI),
increases storage cost and makes every clinical correction a synchronisation problem.

## Decision

1. An **Azure Health Data Services FHIR service (R4)** plays the role of the hospital EHR and is the
   system of record for clinical data: Patient, Practitioner and ServiceRequest (the referral).
2. **Dataverse is the operational layer**: it holds the subset of clinical data that the workflow needs
   (who, what, how urgent) plus the data it owns itself: appointments, follow-up tasks, notifications.
3. Data flows **one way, FHIR → Dataverse**, in this stage. Dataverse never writes clinical fields back.
4. Ownership is decided **per field**, not per table. The integration only writes the fields FHIR owns and never
   touches the fields Dataverse owns (for example the appointment linked to a referral).
   The full list is in [data ownership and mapping](../mapping/data-ownership-and-mapping.md).

| Information | Authority | Why |
|---|---|---|
| Patient demographics and identifiers | FHIR (EHR) | Registered at admission; corrections happen there |
| Practitioner identity | FHIR (EHR) | Maintained by the hospital's master data |
| Referral clinical content (reason, priority, requester, clinical status) | FHIR (EHR) | It is a clinical order signed by a physician |
| Appointment, booking link on the referral | Dataverse | Scheduling is the operational process MediAssist runs |
| Follow-up tasks, email alerts, agent answers | Dataverse / Power Platform | Pure workflow, no clinical meaning |

## Options considered

| Option | Verdict |
|---|---|
| A. Dataverse as the only store (stage 1 status quo) | Rejected: not how hospitals work, no interoperability story |
| B. FHIR as clinical source, Dataverse as operational layer, one-way sync of a subset | **Chosen** |
| C. Virtual health data tables (read FHIR live, store nothing in Dataverse) | Rejected for now: the existing flow, plugin and agent are built on physical tables and would need rework, and virtual tables bring known limits: organisation-level security only, no relevance search, no model-driven charts ([limitations](https://learn.microsoft.com/industry/healthcare/business-applications/virtual-health-data-tables-overview#things-to-remember)). Worth revisiting for high-volume data such as Observation. |
| D. Bi-directional sync (writeback) | Deferred: adds conflict resolution and loop prevention; not needed while Dataverse owns no clinical field |

## Consequences

Positive:

- One clear authority per field, so conflicts are impossible by design in this stage.
- The existing stage 1 automation (urgent referral flow, double-booking plugin, Copilot agent) keeps working
  unchanged: it simply receives records that now come from FHIR.
- Less PHI in Dataverse: only the elements the workflow needs are copied.

Negative / accepted trade-offs:

- Data in Dataverse is eventually consistent (seconds behind FHIR), not real time.
- A user who edits a FHIR-owned field in Dataverse will see it overwritten by the next FHIR update.
  Mitigation for a real project: make those fields read-only on the Dataverse forms.
- Deletes in FHIR are not mirrored as deletes. A `FhirResourceDeleted` event is logged and flagged for a human;
  clinical records are corrected with `entered-in-error`, not erased.

## What would change with real patient data

GDPR and Italian health data rules (data minimisation, purpose limitation, data residency in the EU),
private endpoints instead of public ones, patient consent before data enters the operational system,
and a DPIA (data protection impact assessment). MediAssist uses synthetic data only.
