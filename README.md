# MediAssist — Referrals & Appointments on Microsoft Cloud for Healthcare

Portfolio project built on **Dynamics 365 / Dataverse** with the **Microsoft Cloud for Healthcare** data model (FHIR-based `msemr_*` tables).

## Scope
- Patient referrals (`msemr_referralrequest`) and appointments (`msemr_appointmentemr`)
- C# plugin: prevents double-booking of a practitioner
- Power Automate: urgent-referral alert, appointment reminder
- Copilot Studio agent over referrals and appointments

## Repository layout
| Folder | Content |
|---|---|
| `solution/src` | Unpacked Dataverse solution (`pac solution unpack`) |
| `plugins/` | C# plugin project |
| `data/` | Sample (fictional) test data |
| `docs/` | Data model diagram, screenshots |
| `scripts/` | Export / import scripts |

## Prerequisites
- .NET SDK 8+, Power Platform CLI (`pac`)
- Target environment with Microsoft Cloud for Healthcare installed

## Usage
```bash
pac auth create --environment https://<org>.crm.dynamics.com
./scripts/export.sh          # environment -> repo
./scripts/import.sh          # repo -> environment
```

Publisher prefix: `med`. All data in this repo is fictional.
