# 01 · Client brief: Clinexa Health Software

> **Fictional case.** Clinexa, its customers, people and figures are invented for this portfolio project.
> Numbers marked *(assumption)* are illustrative, not market data. No real patient data is used.

| | |
|---|---|
| Client | Clinexa Health Software S.r.l. (fictional), Milan |
| Client type | Medical software vendor (ISV) selling to Italian hospitals and local health authorities |
| Pilot site | Ospedale Santa Lucia dei Colli (fictional), a public hospital in Lombardy |
| Engagement | Discovery and working prototype ("MediAssist"), Dec 2026 – Jan 2027 |
| Consultant role | Healthcare & Life Sciences solution consultant: requirements, architecture, prototype, regulatory positioning |
| Version | 0.1 · 2026-12-19 |

## 1. Who the client is

Clinexa builds clinical workflow software for Italian providers: outpatient scheduling, waiting-list
management and patient communication. Its customers already run an EHR from another vendor and a regional
booking centre (CUP, *Centro Unico di Prenotazione*). Clinexa does not want to replace either: it wants to sit
between them and coordinate the work.

Clinexa has chosen Microsoft as its platform: Dynamics 365 with the Microsoft Cloud for Healthcare data model
for the operational layer, and Azure Health Data Services as the FHIR interface toward hospital EHRs.
Leadership wants to know whether this stack can carry a new product line before it commits a development team.

## 2. The business problem

In Italy a specialist referral (*impegnativa*) carries a priority class set by the referring physician,
with a maximum waiting time defined by the national waiting-times plan (PNGLA):

| Class | Meaning | Maximum wait |
|---|---|---|
| U | Urgente | 72 hours |
| B | Breve | 10 days |
| D | Differibile | 30 days (visits), 60 days (diagnostic tests) |
| P | Programmata | planned, longer horizon |

At the pilot hospital, referrals are created in the EHR and booked by staff in a different system.
Nobody owns the gap between the two.

- Urgent referrals are discovered late, because staff have to search the EHR to find them.
- About 1 in 8 U-class referrals is booked after the 72-hour limit *(assumption)*.
- Practitioners are sometimes double-booked when two clerks book the same slot.
- Every late urgent referral is a clinical risk for the patient and a compliance finding for the hospital,
  which reports waiting-time performance to the region.

For Clinexa this is a product opportunity: a coordination layer that every customer can connect to its own EHR
through a standard interface, instead of a custom integration per hospital.

## 3. Objectives

| # | Objective | How we will know |
|---|---|---|
| O1 | Every urgent referral created in the EHR is visible to the booking team without manual search | Referral appears in Dynamics 365 within 1 minute of creation in the EHR (prototype target) |
| O2 | No urgent referral stays unbooked unnoticed | An alert and a follow-up task exist for 100% of urgent referrals without an appointment |
| O3 | No practitioner double-booking | Overlapping bookings are blocked at save time |
| O4 | The integration is reusable across customers | EHR connection uses only HL7 FHIR R4; no hospital-specific code in the core mapping |
| O5 | Clinexa can position the product correctly from a regulatory point of view | Documented intended purpose and MDR / AI Act qualification assessment |

Target business outcome for a production rollout *(assumption)*: late U-class bookings from about 12% to under 2%
within six months of go-live.

## 4. Scope of the prototype

In scope (demo by 2027-01-05):

- FHIR R4 interface on Azure Health Data Services acting as the hospital EHR's FHIR API
- Ingestion of **Patient, Practitioner and ServiceRequest** (referral) into Dynamics 365 / Dataverse
- Urgent-referral alerting and follow-up tasks (existing Power Automate flow)
- Double-booking prevention (existing Dataverse plugin)
- A read-only Copilot Studio agent that answers questions about referrals and appointments for staff
- Architecture, data ownership, security and regulatory documentation

Out of scope for this phase:

- Encounter, Observation and other clinical resources (documented for later, not built)
- Integration with the regional CUP and with FSE 2.0 (the Italian electronic health record)
- Writeback from Dynamics 365 to the EHR
- Patient-facing portal or app
- Any feature that suggests a diagnosis, a treatment or a priority class (see section 7)

## 5. Stakeholders

| Stakeholder | Organisation | What they care about | What they need from the project |
|---|---|---|---|
| Chief Product Officer | Clinexa | A product line that sells to many hospitals | Evidence that the Microsoft stack fits; reusable design |
| Head of Engineering | Clinexa | Build effort, maintainability, skills | Architecture decisions with trade-offs (ADRs) |
| Regulatory & Quality Manager | Clinexa | Correct intended purpose, MDR / AI Act exposure | Qualification assessment before marketing claims |
| Data Protection Officer | Clinexa and pilot hospital | GDPR, health data as special category, data residency | Data minimisation, DPIA, audit trail |
| Medical Director | Pilot hospital | Patient safety, waiting-time compliance | Urgent referrals never lost; no system-made clinical decisions |
| Outpatient booking coordinator | Pilot hospital | Daily workload, one place to work | Clear worklist, alerts, no double entry |
| Referring physicians | Pilot hospital | No extra clicks | Integration invisible to them; they keep using the EHR |
| Hospital IT / EHR vendor | Pilot hospital | Security, stability of the EHR | Standard FHIR interface, least-privilege access |

## 6. Constraints and assumptions

- **Standards:** HL7 FHIR R4 toward the EHR; Microsoft Cloud for Healthcare data model in Dataverse, no custom tables.
- **System of record:** the EHR stays authoritative for clinical data; Dynamics 365 runs the operational workflow
  ([ADR 0001](../adr/0001-fhir-service-as-clinical-source.md)).
- **Integration approach:** custom mapping in C#, compared with the Dataverse healthcare APIs
  ([ADR 0002](../adr/0002-custom-mapping-vs-dataverse-healthcare-apis.md)).
- **Data protection:** synthetic data only in the prototype; EU region; a production rollout needs a DPIA and patient
  information under GDPR art. 9 (health data).
- **Time:** the Dynamics 365 sandbox expires around 2027-01-07; the demo is recorded by 2027-01-05.
- **Budget:** prototype on pay-as-you-go Azure with a budget alert; no premium SKUs.

## 7. Regulatory positioning (first view)

Intended purpose proposed for the prototype: *administrative coordination of referrals and appointments*.
The software does not set or change the priority class, does not suggest diagnoses or treatments and does not
interpret clinical data. The priority comes from the referring physician in the EHR.

On that basis the expectation is that the prototype is not a medical device under MDR (EU 2017/745) and that the
Copilot agent, being read-only and administrative, is not a high-risk AI system under the AI Act (EU 2024/1689).
This is a working hypothesis, not a conclusion: it is tested in deliverable 08, regulatory assessment.
Any future feature that ranks patients by clinical urgency would reopen the assessment.

## 8. Open questions for the client

1. Which EHRs do Clinexa's top customers run, and which of them already expose a FHIR R4 API?
2. How should the Italian priority classes (U, B, D, P) be carried in FHIR: in `ServiceRequest.priority`, in an
   extension, or through a national profile? Is there an Italian implementation guide Clinexa must follow?
3. Who owns the booking in production: Clinexa's application or the regional CUP?
4. Does Clinexa plan to market any decision-support feature in the next 24 months? This decides how much
   regulatory work to plan now.
5. Hosting model: one tenant per hospital or a multi-tenant SaaS operated by Clinexa?

## 9. Next deliverables

- 02 · Current state analysis: systems, processes and pain points at the pilot hospital
- 03 · Process as-is / to-be: the referral journey before and after
- Architecture and mapping already drafted: [ADR 0001](../adr/0001-fhir-service-as-clinical-source.md),
  [ADR 0002](../adr/0002-custom-mapping-vs-dataverse-healthcare-apis.md),
  [data ownership and mapping](../mapping/data-ownership-and-mapping.md)
