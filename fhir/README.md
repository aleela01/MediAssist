# FHIR test data and requests

Synthetic FHIR R4 data for the MediAssist stage 2 integration. The people match [data/sample-data.md](../data/sample-data.md).

| File | What it shows |
|---|---|
| `bundles/01-baseline-practitioners-and-patients.json` | Transaction of conditional updates (`PUT Patient?identifier=…`): creates on first run, updates afterwards, never duplicates |
| `bundles/02-urgent-referral-giorgio-greco.json` | Urgent referral as a `ServiceRequest` (category SNOMED CT 3457005 *Patient referral*), linked to its patient and requester through `urn:uuid` references that the server rewrites to real ids; `ifNoneExist` makes it idempotent |
| `bundles/03-invalid-urgent-referral-no-requester.json` | Valid base FHIR but breaks MediAssist rules (urgent without requester or reason): shows why server validation and business validation are different layers |
| `requests.http` | Load, search (token, string, chaining, `_include`, `_revinclude`, `_lastUpdated`), history and `$validate` |

Identifier systems (synthetic): `https://mediassist.example/fhir/sid/patient-mrn`, `.../practitioner-id`, `.../referral-id`.

Mapping and ownership rules: [docs/mapping/data-ownership-and-mapping.md](../docs/mapping/data-ownership-and-mapping.md).
