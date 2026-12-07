\# Teknisk plan



\## 1. ER-diagram och domänmodell



```mermaid

erDiagram

&#x20;   Role ||--o{ User : has

&#x20;   Workshop o|--o{ User : employs

&#x20;   Workshop ||--o{ WarrantyCase : owns

&#x20;   User ||--o{ WarrantyCase : creates

&#x20;   User o|--o{ WarrantyCase : handles

&#x20;   WarrantyCase ||--o{ Decision : has

&#x20;   WarrantyCase ||--o{ CaseHistory : has

&#x20;   WarrantyCase ||--o{ CaseComment : contains

&#x20;   WarrantyCase ||--o{ CaseAttachment : contains

&#x20;   WarrantyCase ||--o{ Notification : generates

&#x20;   User ||--o{ Decision : makes

&#x20;   User o|--o{ Decision : approves

&#x20;   User ||--o{ CaseHistory : records

&#x20;   User ||--o{ CaseComment : writes

&#x20;   User ||--o{ CaseAttachment : uploads

&#x20;   User ||--o{ Notification : receives



&#x20;   Role {

&#x20;       int Id PK

&#x20;       string Name

&#x20;   }



&#x20;   User {

&#x20;       int Id PK

&#x20;       int RoleId FK

&#x20;       int WorkshopId FK "Nullable"

&#x20;       string Name

&#x20;       string Email

&#x20;       string PasswordHash

&#x20;   }



&#x20;   Workshop {

&#x20;       int Id PK

&#x20;       string Name

&#x20;   }



&#x20;   WarrantyCase {

&#x20;       int Id PK

&#x20;       int WorkshopId FK

&#x20;       int CreatedById FK

&#x20;       int AssignedHandlerId FK "Nullable"

&#x20;       string VIN

&#x20;       string VehicleModel

&#x20;       int Mileage

&#x20;       string FaultDescription

&#x20;       decimal EstimatedCost

&#x20;       string RequestedType

&#x20;       string Status

&#x20;       bool VehicleAtWorkshop

&#x20;       datetime CreatedAt

&#x20;       datetime SubmittedAt "Nullable"

&#x20;   }



&#x20;   Decision {

&#x20;       int Id PK

&#x20;       int WarrantyCaseId FK

&#x20;       int DecidedById FK

&#x20;       string CaseType

&#x20;       string Outcome

&#x20;       decimal ApprovedAmount

&#x20;       string Motivation

&#x20;       string ApprovalStatus

&#x20;       int ApprovedById FK "Nullable"

&#x20;       datetime DecidedAt

&#x20;   }



&#x20;   CaseHistory {

&#x20;       int Id PK

&#x20;       int WarrantyCaseId FK

&#x20;       int UserId FK

&#x20;       string PreviousStatus

&#x20;       string NewStatus

&#x20;       string Description

&#x20;       datetime CreatedAt

&#x20;   }



&#x20;   CaseComment {

&#x20;       int Id PK

&#x20;       int WarrantyCaseId FK

&#x20;       int UserId FK

&#x20;       string Message

&#x20;       bool IsInternal

&#x20;       datetime CreatedAt

&#x20;   }



&#x20;   CaseAttachment {

&#x20;       int Id PK

&#x20;       int WarrantyCaseId FK

&#x20;       int UserId FK

&#x20;       string FileName

&#x20;       string FilePath

&#x20;       datetime UploadedAt

&#x20;   }



&#x20;   Notification {

&#x20;       int Id PK

&#x20;       int UserId FK

&#x20;       int WarrantyCaseId FK

&#x20;       string Message

&#x20;       bool IsRead

&#x20;       datetime CreatedAt

&#x20;   }

```

\## 2. Arkitektur



Systemet byggs som en webbapplikation med React som frontend,

ASP.NET Core Web API som backend och SQL Server som databas.

Entity Framework Core används för databashantering.



\### Arkitekturdiagram



```mermaid

flowchart TD

&#x20;   A\[Frontend - React] -->|HTTP / JSON| B\[API - ASP.NET Core]

&#x20;   B --> C\[Application]

&#x20;   C --> D\[Domain]

&#x20;   B --> E\[Infrastructure]

&#x20;   E --> C

&#x20;   E --> D

&#x20;   E --> F\[(SQL Server)]

```



\### Ansvarsfördelning



| Lager | Ansvar |

|---|---|

| Frontend | Användargränssnitt, formulär och presentation av ärenden |

| API | Controllers, endpoints, autentisering och auktorisering |

| Application | Use cases, affärslogik och validering |

| Domain | Entiteter, domänregler och enums |

| Infrastructure | Entity Framework Core, repositories och databashantering |



\### Teknikval



\- Frontend: React

\- Backend: ASP.NET Core Web API (.NET 10)

\- Programmeringsspråk: C# och JavaScript

\- Databas: SQL Server

\- ORM: Entity Framework Core

\- Versionshantering: Git och GitHub

\- CI/CD: GitHub Actions



\## 3. API-endpoints



\### Autentisering



| Metod | Endpoint | Beskrivning |

|---|---|---|

| POST | /api/auth/login | Logga in |

| GET | /api/auth/me | Hämta inloggad användare |



\### Ärendehantering



| Metod | Endpoint | Beskrivning |

|---|---|---|

| GET | /api/cases | Lista, söka och filtrera ärenden |

| GET | /api/cases/{id} | Hämta ärendedetaljer |

| POST | /api/cases | Skapa utkast |

| PUT | /api/cases/{id} | Uppdatera utkast eller komplettering |

| POST | /api/cases/{id}/submit | Skicka in ärende |

| GET | /api/cases/{id}/history | Visa ärendehistorik |

| GET | /api/cases/duplicates | Kontrollera öppna ärenden med samma VIN |

| POST | /api/cases/{id}/attachments | Ladda upp bilder |

| GET | /api/cases/{id}/attachments | Visa bifogade bilder |



\### Handläggning och beslut



| Metod | Endpoint | Beskrivning |

|---|---|---|

| GET | /api/cases/queue | Hämta prioriterad ärendekö |

| POST | /api/cases/{id}/request-information | Begär komplettering |

| POST | /api/cases/{id}/complement | Skicka komplettering |

| POST | /api/cases/{id}/decision | Registrera beslut och motivering |

| POST | /api/cases/{id}/approve | Godkänn stort belopp |

| POST | /api/cases/{id}/reject | Avslå stort belopp |

| POST | /api/cases/{id}/reopen | Återöppna ärende |

| PATCH | /api/cases/{id}/assign | Tilldela eller byt handläggare |



\### Kommentarer



| Metod | Endpoint | Beskrivning |

|---|---|---|

| GET | /api/cases/{id}/comments | Hämta tillåtna kommentarer |

| POST | /api/cases/{id}/comments | Lägg till kommentar eller intern anteckning |



\### Statistik



| Metod | Endpoint | Beskrivning |

|---|---|---|

| GET | /api/statistics/decision-time | Visa beslutstider |

| GET | /api/statistics/workshops | Visa antal ärenden per verkstad |

| GET | /api/statistics/vehicle-models | Visa återkommande fel per bilmodell |

| GET | /api/statistics/handlers | Visa beslutstider per handläggare |



\### Notiser



| Metod | Endpoint | Beskrivning |

|---|---|---|

| GET | /api/notifications | Hämta användarens notiser |

| PATCH | /api/notifications/{id}/read | Markera notis som läst |



\## 4. Behörighetsmatris



| Funktion | Servicerådgivare | Handläggare | Teamledare |

|---|---|---|---|

| Logga in | Ja | Ja | Ja |

| Skapa ärende | Ja | Nej | Nej |

| Spara och redigera utkast | Egna verkstadens | Nej | Nej |

| Skicka in ärende | Egna verkstadens | Nej | Nej |

| Visa ärenden | Egna verkstadens | Ja | Alla |

| Söka och filtrera ärenden | Egna verkstadens | Ja | Alla |

| Visa ärendehistorik | Egna verkstadens | Ja | Ja |

| Visa ärendekö | Nej | Ja | Ja |

| Begära komplettering | Nej | Ja | Nej |

| Lämna komplettering | Egna verkstadens | Nej | Nej |

| Fatta beslut | Nej | Ja | Nej |

| Godkänna belopp över 20 000 kr | Nej | Nej | Ja |

| Avslå belopp över 20 000 kr | Nej | Nej | Ja |

| Återöppna ärende | Nej | Ja | Nej |

| Byta handläggare | Nej | Nej | Ja |

| Skriva kommentarer | Egna verkstadens | Ja | Ja |

| Visa interna anteckningar | Nej | Ja | Ja |

| Skriva interna anteckningar | Nej | Ja | Ja |

| Visa statistik | Nej | Ja | Ja |

| Visa statistik per handläggare | Nej | Nej | Ja |

| Visa egna notiser | Ja | Ja | Ja |

| Radera inskickade ärenden | Nej | Nej | Nej |



\### Behörighetskontroll



\- Behörigheter kontrolleras i backend.

\- Servicerådgivare får endast komma åt den egna verkstadens ärenden.

\- Interna anteckningar får inte visas för servicerådgivare.

\- Beslut över 20 000 kr kräver teamledarens godkännande.

\- Teamledaren får inte ändra handläggarens motivering.

\- Inskickade ärenden får inte raderas.



\## 5. Mätvärden



\### Mätvärde 1 – Genomsnittlig beslutstid



\- Syfte: Mäta hur lång tid det tar att fatta beslut.

\- Mätning: Tiden från inskickat ärende till slutgiltigt beslut.

\- Väntetid hos verkstaden vid komplettering räknas bort.

\- Enhet: Arbetsdagar.

\- Mål: Högst två arbetsdagar i genomsnitt.

\- Datakälla: WarrantyCase, Decision och CaseHistory.



\### Mätvärde 2 – Andel ärenden beslutade inom två arbetsdagar



\- Syfte: Mäta hur väl systemet uppfyller kundens tidsmål.

\- Mätning: Antal ärenden beslutade inom två arbetsdagar

&#x20; dividerat med totalt antal beslutade ärenden.

\- Väntetid hos verkstaden vid komplettering räknas bort.

\- Enhet: Procent.

\- Datakälla: WarrantyCase, Decision och CaseHistory.



Formel:



(Antal ärenden beslutade inom två arbetsdagar /

Totalt antal beslutade ärenden) \* 100

