# Teknisk plan



## 1. ER-diagram och domänmodell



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

Entity Framework Core används för databashantering.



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



### Ansvarsfördelning



| Lager | Ansvar |

|---|---|

| Frontend | Användargränssnitt, formulär och presentation av ärenden |

| API | Controllers, endpoints, autentisering och auktorisering |

| Application | Use cases, affärslogik och validering |

| Domain | Entiteter, domänregler och enums |

| Infrastructure | Entity Framework Core, repositories och databashantering |



### Teknikval



- Frontend: React

- Backend: ASP.NET Core Web API (.NET 10)

- Programmeringsspråk: C# och JavaScript

- Databas: SQL Server

- ORM: Entity Framework Core

- Versionshantering: Git och GitHub

- CI/CD: GitHub Actions



## 3. API-endpoints



### Autentisering



| Metod | Endpoint | Beskrivning |

|---|---|---|

| POST | /api/auth/login | Logga in |

| GET | /api/auth/me | Hämta inloggad användare |



### Ärendehantering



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



### Handläggning och beslut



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



### Kommentarer



| Metod | Endpoint | Beskrivning |

|---|---|---|

| GET | /api/cases/{id}/comments | Hämta tillåtna kommentarer |

| POST | /api/cases/{id}/comments | Lägg till kommentar eller intern anteckning |



### Statistik



| Metod | Endpoint | Beskrivning |

|---|---|---|

| GET | /api/statistics/decision-time | Visa beslutstider |

| GET | /api/statistics/workshops | Visa antal ärenden per verkstad |

| GET | /api/statistics/vehicle-models | Visa återkommande fel per bilmodell |

| GET | /api/statistics/handlers | Visa beslutstider per handläggare |



### Notiser



| Metod | Endpoint | Beskrivning |

|---|---|---|

| GET | /api/notifications | Hämta användarens notiser |

| PATCH | /api/notifications/{id}/read | Markera notis som läst |



## 4. Behörighetsmatris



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



### Behörighetskontroll



- Behörigheter kontrolleras i backend.

- Servicerådgivare får endast komma åt den egna verkstadens ärenden.

- Interna anteckningar får inte visas för servicerådgivare.

- Beslut över 20 000 kr kräver teamledarens godkännande.

- Teamledaren får inte ändra handläggarens motivering.

- Inskickade ärenden får inte raderas.



## 5. Mätvärden



### Mätvärde 1 – Genomsnittlig beslutstid



- Syfte: Mäta hur lång tid det tar att fatta beslut.

- Mätning: Tiden från inskickat ärende till slutgiltigt beslut.

- Väntetid hos verkstaden vid komplettering räknas bort.

- Enhet: Arbetsdagar.

- Mål: Högst två arbetsdagar i genomsnitt.

- Datakälla: WarrantyCase, Decision och CaseHistory.



### Mätvärde 2 – Andel ärenden beslutade inom två arbetsdagar



- Syfte: Mäta hur väl systemet uppfyller kundens tidsmål.

- Mätning: Antal ärenden beslutade inom två arbetsdagar

  dividerat med totalt antal beslutade ärenden.

- Väntetid hos verkstaden vid komplettering räknas bort.

- Enhet: Procent.

- Datakälla: WarrantyCase, Decision och CaseHistory.



Formel:



(Antal ärenden beslutade inom två arbetsdagar /

Totalt antal beslutade ärenden) * 100



