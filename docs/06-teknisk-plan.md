# Teknisk plan



## 1. ER-diagram och domÃ¤nmodell



```mermaid

erDiagram

    Role ||--o{ User : has

    Workshop o|--o{ User : employs

    Workshop ||--o{ WarrantyCase : owns

    User ||--o{ WarrantyCase : creates

    User o|--o{ WarrantyCase : handles

    WarrantyCase ||--o{ Decision : has

    WarrantyCase ||--o{ CaseHistory : has

    WarrantyCase ||--o{ CaseComment : contains

    WarrantyCase ||--o{ CaseAttachment : contains

    WarrantyCase ||--o{ Notification : generates

    User ||--o{ Decision : makes

    User o|--o{ Decision : approves

    User ||--o{ CaseHistory : records

    User ||--o{ CaseComment : writes

    User ||--o{ CaseAttachment : uploads

    User ||--o{ Notification : receives



    Role {

        int Id PK

        string Name

    }



    User {

        int Id PK

        int RoleId FK

        int WorkshopId FK "Nullable"

        string Name

        string Email

        string PasswordHash

    }



    Workshop {

        int Id PK

        string Name

    }



    WarrantyCase {

        int Id PK

        int WorkshopId FK

        int CreatedById FK

        int AssignedHandlerId FK "Nullable"

        string VIN

        string VehicleModel

        int Mileage

        string FaultDescription

        decimal EstimatedCost

        string RequestedType

        string Status

        bool VehicleAtWorkshop

        datetime CreatedAt

        datetime SubmittedAt "Nullable"

    }



    Decision {

        int Id PK

        int WarrantyCaseId FK

        int DecidedById FK

        string CaseType

        string Outcome

        decimal ApprovedAmount

        string Motivation

        string ApprovalStatus

        int ApprovedById FK "Nullable"

        datetime DecidedAt

    }



    CaseHistory {

        int Id PK

        int WarrantyCaseId FK

        int UserId FK

        string PreviousStatus

        string NewStatus

        string Description

        datetime CreatedAt

    }



    CaseComment {

        int Id PK

        int WarrantyCaseId FK

        int UserId FK

        string Message

        bool IsInternal

        datetime CreatedAt

    }



    CaseAttachment {

        int Id PK

        int WarrantyCaseId FK

        int UserId FK

        string FileName

        string FilePath

        datetime UploadedAt

    }



    Notification {

        int Id PK

        int UserId FK

        int WarrantyCaseId FK

        string Message

        bool IsRead

        datetime CreatedAt

    }

```

## 2. Arkitektur



Systemet byggs som en webbapplikation med React som frontend,

ASP.NET Core Web API som backend och SQL Server som databas.

Entity Framework Core anvÃ¤nds fÃ¶r databashantering.



### Arkitekturdiagram



```mermaid

flowchart TD

    A[Frontend - React] -->|HTTP / JSON| B[API - ASP.NET Core]

    B --> C[Application]

    C --> D[Domain]

    B --> E[Infrastructure]

    E --> C

    E --> D

    E --> F[(SQL Server)]

```



### AnsvarsfÃ¶rdelning



| Lager | Ansvar |

|---|---|

| Frontend | AnvÃ¤ndargrÃ¤nssnitt, formulÃ¤r och presentation av Ã¤renden |

| API | Controllers, endpoints, autentisering och auktorisering |

| Application | Use cases, affÃ¤rslogik och validering |

| Domain | Entiteter, domÃ¤nregler och enums |

| Infrastructure | Entity Framework Core, repositories och databashantering |



### Teknikval



- Frontend: React

- Backend: ASP.NET Core Web API (.NET 10)

- ProgrammeringssprÃ¥k: C# och JavaScript

- Databas: SQL Server

- ORM: Entity Framework Core

- Versionshantering: Git och GitHub

- CI/CD: GitHub Actions



## 3. API-endpoints



### Autentisering



| Metod | Endpoint | Beskrivning |

|---|---|---|

| POST | /api/auth/login | Logga in |

| GET | /api/auth/me | HÃ¤mta inloggad anvÃ¤ndare |



### Ã„rendehantering



| Metod | Endpoint | Beskrivning |

|---|---|---|

| GET | /api/cases | Lista, sÃ¶ka och filtrera Ã¤renden |

| GET | /api/cases/{id} | HÃ¤mta Ã¤rendedetaljer |

| POST | /api/cases | Skapa utkast |

| PUT | /api/cases/{id} | Uppdatera utkast eller komplettering |

| POST | /api/cases/{id}/submit | Skicka in Ã¤rende |

| GET | /api/cases/{id}/history | Visa Ã¤rendehistorik |

| GET | /api/cases/duplicates | Kontrollera Ã¶ppna Ã¤renden med samma VIN |

| POST | /api/cases/{id}/attachments | Ladda upp bilder |

| GET | /api/cases/{id}/attachments | Visa bifogade bilder |



### HandlÃ¤ggning och beslut



| Metod | Endpoint | Beskrivning |

|---|---|---|

| GET | /api/cases/queue | HÃ¤mta prioriterad Ã¤rendekÃ¶ |

| POST | /api/cases/{id}/request-information | BegÃ¤r komplettering |

| POST | /api/cases/{id}/complement | Skicka komplettering |

| POST | /api/cases/{id}/decision | Registrera beslut och motivering |

| POST | /api/cases/{id}/approve | GodkÃ¤nn stort belopp |

| POST | /api/cases/{id}/reject | AvslÃ¥ stort belopp |

| POST | /api/cases/{id}/reopen | Ã…terÃ¶ppna Ã¤rende |

| PATCH | /api/cases/{id}/assign | Tilldela eller byt handlÃ¤ggare |



### Kommentarer



| Metod | Endpoint | Beskrivning |

|---|---|---|

| GET | /api/cases/{id}/comments | HÃ¤mta tillÃ¥tna kommentarer |

| POST | /api/cases/{id}/comments | LÃ¤gg till kommentar eller intern anteckning |



### Statistik



| Metod | Endpoint | Beskrivning |

|---|---|---|

| GET | /api/statistics/decision-time | Visa beslutstider |

| GET | /api/statistics/workshops | Visa antal Ã¤renden per verkstad |

| GET | /api/statistics/vehicle-models | Visa Ã¥terkommande fel per bilmodell |

| GET | /api/statistics/handlers | Visa beslutstider per handlÃ¤ggare |



### Notiser



| Metod | Endpoint | Beskrivning |

|---|---|---|

| GET | /api/notifications | HÃ¤mta anvÃ¤ndarens notiser |

| PATCH | /api/notifications/{id}/read | Markera notis som lÃ¤st |



## 4. BehÃ¶righetsmatris



| Funktion | ServicerÃ¥dgivare | HandlÃ¤ggare | Teamledare |

|---|---|---|---|

| Logga in | Ja | Ja | Ja |

| Skapa Ã¤rende | Ja | Nej | Nej |

| Spara och redigera utkast | Egna verkstadens | Nej | Nej |

| Skicka in Ã¤rende | Egna verkstadens | Nej | Nej |

| Visa Ã¤renden | Egna verkstadens | Ja | Alla |

| SÃ¶ka och filtrera Ã¤renden | Egna verkstadens | Ja | Alla |

| Visa Ã¤rendehistorik | Egna verkstadens | Ja | Ja |

| Visa Ã¤rendekÃ¶ | Nej | Ja | Ja |

| BegÃ¤ra komplettering | Nej | Ja | Nej |

| LÃ¤mna komplettering | Egna verkstadens | Nej | Nej |

| Fatta beslut | Nej | Ja | Nej |

| GodkÃ¤nna belopp Ã¶ver 20 000 kr | Nej | Nej | Ja |

| AvslÃ¥ belopp Ã¶ver 20 000 kr | Nej | Nej | Ja |

| Ã…terÃ¶ppna Ã¤rende | Nej | Ja | Nej |

| Byta handlÃ¤ggare | Nej | Nej | Ja |

| Skriva kommentarer | Egna verkstadens | Ja | Ja |

| Visa interna anteckningar | Nej | Ja | Ja |

| Skriva interna anteckningar | Nej | Ja | Ja |

| Visa statistik | Nej | Ja | Ja |

| Visa statistik per handlÃ¤ggare | Nej | Nej | Ja |

| Visa egna notiser | Ja | Ja | Ja |

| Radera inskickade Ã¤renden | Nej | Nej | Nej |



### BehÃ¶righetskontroll



- BehÃ¶righeter kontrolleras i backend.

- ServicerÃ¥dgivare fÃ¥r endast komma Ã¥t den egna verkstadens Ã¤renden.

- Interna anteckningar fÃ¥r inte visas fÃ¶r servicerÃ¥dgivare.

- Beslut Ã¶ver 20 000 kr krÃ¤ver teamledarens godkÃ¤nnande.

- Teamledaren fÃ¥r inte Ã¤ndra handlÃ¤ggarens motivering.

- Inskickade Ã¤renden fÃ¥r inte raderas.



## 5. MÃ¤tvÃ¤rden



### MÃ¤tvÃ¤rde 1 â€“ Genomsnittlig beslutstid



- Syfte: MÃ¤ta hur lÃ¥ng tid det tar att fatta beslut.

- MÃ¤tning: Tiden frÃ¥n inskickat Ã¤rende till slutgiltigt beslut.

- VÃ¤ntetid hos verkstaden vid komplettering rÃ¤knas bort.

- Enhet: Arbetsdagar.

- MÃ¥l: HÃ¶gst tvÃ¥ arbetsdagar i genomsnitt.

- DatakÃ¤lla: WarrantyCase, Decision och CaseHistory.



### MÃ¤tvÃ¤rde 2 â€“ Andel Ã¤renden beslutade inom tvÃ¥ arbetsdagar



- Syfte: MÃ¤ta hur vÃ¤l systemet uppfyller kundens tidsmÃ¥l.

- MÃ¤tning: Antal Ã¤renden beslutade inom tvÃ¥ arbetsdagar

  dividerat med totalt antal beslutade Ã¤renden.

- VÃ¤ntetid hos verkstaden vid komplettering rÃ¤knas bort.

- Enhet: Procent.

- DatakÃ¤lla: WarrantyCase, Decision och CaseHistory.



Formel:



(Antal Ã¤renden beslutade inom tvÃ¥ arbetsdagar /

Totalt antal beslutade Ã¤renden) * 100


