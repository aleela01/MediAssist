# Architecture Decision Records

Each ADR records one decision: the context, the options considered, the choice and its consequences.
Format: a lightweight version of [Michael Nygard's template](https://cognitect.com/blog/2011/11/15/documenting-architecture-decisions).

| ADR | Decision | Status |
|---|---|---|
| [0001](0001-fhir-service-as-clinical-source.md) | The FHIR service is the clinical source of truth; Dataverse is the operational layer | Accepted |
| [0002](0002-custom-mapping-vs-dataverse-healthcare-apis.md) | Custom C# mapping instead of the Dataverse healthcare APIs | Accepted |

Planned: 0003 event-driven ingestion (Event Grid vs polling vs Logic Apps), 0004 identity and least privilege.
