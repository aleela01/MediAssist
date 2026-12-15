# Sample data (fictional)

All names and emails are invented. Created via Dataverse Web API.

## Practitioners (contact, msemr_contacttype = Practitioner)
| Name | Email |
|---|---|
| Marco Bianchi | marco.bianchi@mediassist.example |
| Giulia Ferrari | giulia.ferrari@mediassist.example |
| Luca Romano | luca.romano@mediassist.example |

## Patients (contact, msemr_contacttype = Patient)
| Name | Gender | Birth date |
|---|---|---|
| Anna Colombo | F | 1958-03-12 |
| Paolo Ricci | M | 1971-07-25 |
| Sara Marino | F | 1989-11-02 |
| Giorgio Greco | M | 1945-01-30 |
| Elena Bruno | F | 2001-05-18 |

## Appointments (msemr_appointmentemr, status Booked, 30 min)
| Patient | Practitioner | When (relative to load day) |
|---|---|---|
| Anna Colombo | Marco Bianchi | +1 day 08:00 UTC |
| Paolo Ricci | Giulia Ferrari | +1 day 09:00 UTC |
| Sara Marino | Marco Bianchi | +2 days 10:00 UTC |
| Giorgio Greco | Luca Romano | +3 days 14:00 UTC |

## Referrals (msemr_referralrequest, status Active, intent Order)
| Patient | Requester | Priority | Reason | Linked appointment |
|---|---|---|---|---|
| Anna Colombo | Luca Romano | Urgent | Cardiology – chest pain on exertion | yes |
| Paolo Ricci | Luca Romano | Routine | Dermatology – skin lesion check | yes |
| Giorgio Greco | Giulia Ferrari | Urgent | Neurology – recurrent dizziness | no |
| Elena Bruno | Luca Romano | Routine | Endocrinology – thyroid follow-up | no |
| Sara Marino | Giulia Ferrari | Urgent | Cardiology – palpitations (used to test the flow) | no |

## Follow-up tasks
Created automatically by the flow for urgent referrals without an appointment (e.g. *URGENT: book appointment for Sara Marino*).
