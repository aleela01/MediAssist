# MediAssist — Urgent Referrals & Appointments on Dynamics 365 Healthcare

A portfolio project built on **Microsoft Dynamics 365 / Dataverse** using the **Microsoft Cloud for Healthcare** data model (based on the HL7 **FHIR** standard).

> All patients, practitioners and clinical data in this project are **fictional**.

---

## What this solves (in plain words)

In a clinic, a doctor sends a patient to a specialist with a **referral**. Two things often go wrong:

1. **A doctor gets double-booked** — two patients are scheduled in the same time slot.
2. **An urgent referral is forgotten** — nobody books the appointment in time.

MediAssist prevents both automatically:

| Problem | What MediAssist does |
|---|---|
| Double booking | Blocks the save and tells the user which slot is already taken |
| Urgent referral without appointment | Creates a high-priority follow-up task for the staff **and** sends an email alert |

---

## How it works

```mermaid
flowchart LR
    A[Doctor creates<br/>URGENT referral] --> B{Has an<br/>appointment?}
    B -- Yes --> C[Nothing to do]
    B -- No --> D[Power Automate flow]
    D --> E[Follow-up task<br/>due in 24h]
    D --> F[Email alert<br/>to the clinic]

    G[Staff books<br/>appointment] --> H{Practitioner already<br/>busy in that slot?}
    H -- Yes --> I[C# plugin blocks the save<br/>with a clear message]
    H -- No --> J[Appointment saved]
```

---

## Data model

MediAssist reuses the standard **Cloud for Healthcare** tables instead of inventing new ones:

```mermaid
erDiagram
    CONTACT_PATIENT ||--o{ REFERRAL_REQUEST : "is subject of"
    CONTACT_PRACTITIONER ||--o{ REFERRAL_REQUEST : "requests"
    REFERRAL_REQUEST |o--o| APPOINTMENT_EMR : "is booked as"
    CONTACT_PATIENT ||--o{ APPOINTMENT_EMR : "attends"
    CONTACT_PRACTITIONER ||--o{ APPOINTMENT_EMR : "performs"
    CONTACT_PATIENT ||--o{ TASK : "follow-up for"

    CONTACT_PATIENT {
        string fullname
        date birthdate
        choice msemr_contacttype "Patient"
    }
    CONTACT_PRACTITIONER {
        string fullname
        string emailaddress1
        choice msemr_contacttype "Practitioner"
    }
    REFERRAL_REQUEST {
        string msemr_name "reason"
        choice msemr_priority "Routine / Urgent / Asap / Stat"
        choice msemr_status "Draft / Active / Completed ..."
        lookup msemr_subjectpatient
        lookup msemr_requesteragentpractitioner
        lookup msemr_appointmentemr
    }
    APPOINTMENT_EMR {
        datetime msemr_starttime
        datetime msemr_endtime
        choice msemr_appointmentstatus "Booked / Cancelled / No Show ..."
        lookup msemr_actorpatient
        lookup msemr_actorpractitioner
    }
    TASK {
        string subject
        choice prioritycode "High"
        datetime scheduledend "+24h"
    }
```

| Business concept | Dataverse table |
|---|---|
| Patient / Practitioner | `contact` (distinguished by `msemr_contacttype`) |
| Referral | `msemr_referralrequest` (FHIR ReferralRequest / ServiceRequest) |
| Appointment | `msemr_appointmentemr` (FHIR Appointment, an activity) |
| Follow-up | `task` (regarding the patient) |

---

## Features

### 1. Double-booking prevention — C# plugin
`plugins/MediAssist.Plugins/PreventPractitionerDoubleBooking.cs`

- Runs **synchronously, PreOperation**, on Create and Update of `msemr_appointmentemr`
- Checks for any overlapping appointment of the same practitioner (`start < newEnd AND end > newStart`)
- Ignores Cancelled / No Show / Entered-in-Error appointments
- On Update, excludes the record itself and reads unchanged values from a **Pre-Image**

![Plugin blocking a double booking](docs/images/plugin-error.jpg)

### 2. Urgent referral alert — Power Automate
Flow: **MediAssist - Urgent referral without appointment**

- Trigger: Dataverse row added/modified, filtered to `priority = Urgent AND status = Active AND no appointment`
- Creates a **High-priority task** on the patient's timeline, due in 24 hours
- Sends an **email alert** (Office 365 Outlook)

![Email alert](docs/images/email.png)

![Follow-up task on the patient timeline](docs/images/task.jpg)

### 3. AI agent — Copilot Studio
Agent: **MediAssist Agent** (generative orchestration, Dataverse knowledge)

- Knowledge sources: `msemr_referralrequest`, `msemr_appointmentemr`, `contact`
- Instructions: answer only from Dataverse data, never invent patients or dates, no medical advice, flag referrals that are **Urgent + Active + without appointment**, reply in the user's language
- Example: *"Which urgent referrals still have no appointment?"*

![Copilot Studio agent answering from Dataverse](docs/images/agent.jpg)

---

## Stage 2 (in progress): FHIR integration

An Azure Health Data Services FHIR service plays the hospital EHR. Referrals created there as FHIR R4
`ServiceRequest` resources flow into the `msemr_*` tables and trigger the existing automation.

- [ADR 0001](docs/adr/0001-fhir-service-as-clinical-source.md): FHIR is the clinical source of truth, Dataverse the operational layer
- [ADR 0002](docs/adr/0002-custom-mapping-vs-dataverse-healthcare-apis.md): custom C# mapping vs the Dataverse healthcare APIs
- [Data ownership and mapping](docs/mapping/data-ownership-and-mapping.md): what is kept, transformed, referenced or dropped, field by field
- [Synthetic FHIR bundles and requests](fhir/README.md)

---

## Tech stack

- Dynamics 365 / Dataverse · Microsoft Cloud for Healthcare (FHIR-based data model)
- C# (.NET Framework 4.6.2) Dataverse plugin
- Power Automate cloud flow with connection references
- Copilot Studio agent with Dataverse knowledge
- Power Platform CLI (`pac`) for ALM, Git for source control

## Repository layout

| Folder | Content |
|---|---|
| `solution/src` | Unpacked Dataverse solution (`pac solution unpack`) — plugin registration, flow, connection references |
| `plugins/` | C# plugin project |
| `data/` | Description of the fictional test data |
| `docs/adr/` | Architecture decision records |
| `docs/mapping/` | FHIR → Dataverse data ownership and mapping |
| `docs/images/` | Screenshots used in this README |
| `fhir/` | Synthetic FHIR bundles and REST requests |
| `scripts/` | Export / import scripts |

## Run it yourself

Prerequisites: .NET SDK 8+, Power Platform CLI, an environment with **Microsoft Cloud for Healthcare** installed.

```bash
pac auth create --environment https://<your-org>.crm.dynamics.com
./scripts/import.sh          # pack solution/src and import it
```

After import, open the flow and set its connections (Dataverse, Office 365 Outlook).

To save changes back to the repo:

```bash
./scripts/export.sh          # environment -> repo
```

Publisher prefix: `med`.
