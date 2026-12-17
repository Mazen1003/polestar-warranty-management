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
        string VIN "Nullable"
        string VehicleModel "Nullable"
        datetime FirstRegistrationDate "Nullable"
        int Mileage "Nullable"
        string FaultDescription "Nullable"
        decimal EstimatedCost "Nullable"
        string RequestedType "Nullable"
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
        datetime FinalizedAt "Nullable"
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

### Utkast och inskickning

- Ett utkast får sparas med ofullständiga uppgifter.
  Därför är ärendets uppgifter nullbara i databasen.
- Vid inskickning krävs chassinummer, mätarställning,
  felbeskrivning, uppskattad kostnad och ärendetyp.
- Endast utkast kan skickas in. Uppgifterna kan ändras
  i utkast och när ärendet behöver kompletteras.

### Komplettering

- Handläggarens begäran och verkstadens svar sparas
  i ärendets historik.
- Ärendet behåller sin handläggare och SubmittedAt.

### Beslutsregler

#### Goodwill

- Bilens ålder beräknas utifrån FirstRegistrationDate.
- Riktlinjen för goodwill är att bilen är yngre än
  fem år och har gått under 100 000 km.
- Handläggaren gör den slutliga bedömningen.

#### Godkänt belopp

- Handläggaren måste ha tagit ärendet för att fatta beslut.
- Godkänt gäller hela den uppskattade kostnaden.
- Delvis godkänt kräver ett belopp som är större än 0
  och lägre än den uppskattade kostnaden.
- Avslaget ger beloppet 0 kr.
- Verkstaden ser beslutet först när det är slutgiltigt.

#### Beloppsgräns

Föreslagen tolkning av kundens beloppsgräns:

- Gränsen på 20 000 kr gäller beloppet som
  handläggaren föreslår att godkänna, inte
  verkstadens uppskattade kostnad.
- Belopp över 20 000 kr kräver teamledarens godkännande.
- Belopp på exakt 20 000 kr kräver inte godkännande.
- Ärendet får status Väntar på teamledare när
  godkännande krävs.

#### Teamledarens beslut

- Vid godkännande får ärendet status Beslutat.
- Vid avslag återgår ärendet enligt föreslagen
  hanteringsregel till handläggaren för en ny
  bedömning med status Inskickat.
- Teamledaren får inte ändra handläggarens motivering.
- Godkännande och avslag registreras i historiken.
- Tidigare beslut och motiveringar bevaras.
- FinalizedAt sätts när ett slutgiltigt beslut fattas.

Tolkningen av vilket belopp gränsen gäller och
hanteringen vid teamledarens avslag behöver
bekräftas av kunden.

## 2. Arkitektur

Systemet byggs som en webbapplikation med React som frontend,
ASP.NET Core Web API som backend och PostgreSQL som databas.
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
    E --> F[(PostgreSQL)]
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
- Databas: PostgreSQL. Planen var först SQL Server, men Renders gratisnivå
  stöder bara PostgreSQL och läraren har godkänt bytet.
- Driftsättning: Docker på Render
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
| GET | /api/cases/{id}/previous-decisions | Visa tidigare beslut för samma bilmodell |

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
| GET | /api/statistics/approval-rate | Visa andel godkända ärenden |
| GET | /api/statistics/case-types | Visa statistik per ärendetyp |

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
| Visa ärenden | Egna verkstadens | Inskickade ärenden från alla verkstäder | Alla |
| Söka och filtrera ärenden | Egna verkstadens | Tillåtna ärenden | Alla |
| Visa ärendehistorik | Egna verkstadens, utan interna anteckningar | Tillåtna ärenden | Alla |
| Visa ärendekö | Nej | Ja | Ja |
| Begära komplettering | Nej | Ja | Nej |
| Lämna komplettering | Egna verkstadens | Nej | Nej |
| Fatta beslut | Nej | Ja | Nej |
| Godkänna belopp över 20 000 kr | Nej | Nej | Ja |
| Avslå belopp över 20 000 kr | Nej | Nej | Ja |
| Återöppna ärende | Nej | Ja | Nej |
| Byta handläggare | Nej | Nej | Ja |
| Skriva kommentarer | Egna verkstadens | Tillåtna ärenden | Inte specificerat |
| Visa interna anteckningar | Nej | Tillåtna ärenden | Ja |
| Skriva interna anteckningar | Nej | Ja | Inte specificerat |
| Bifoga bilder | Egna verkstadens utkast och kompletteringar | Nej | Nej |
| Visa bifogade bilder | Egna verkstadens | Tillåtna ärenden | Alla |
| Visa tidigare beslut per bilmodell | Nej | Ja | Ja |
| Visa övergripande statistik | Nej | Ja | Ja |
| Visa statistik per handläggare | Nej | Nej | Ja |
| Visa egna notiser | Ja | Ja | Ja |
| Radera inskickade ärenden | Nej | Nej | Nej |

### Dataåtkomst per roll

#### Servicerådgivare

- Ser samtliga ärenden som tillhör den egna verkstaden,
  även ärenden som skapats av andra kollegor.
- Ser status, beslut, motiveringar, bilder,
  kommentarer och tillåten historik.
- Ser inte andra verkstäders ärenden.
- Ser inte interna anteckningar.
- Har inte tillgång till statistik.
- Ser endast sina egna notiser.

#### Handläggare

- Ser inskickade ärenden från verkstäderna i
  den gemensamma ärendekön.
- Ser ärendeinformation, bilder, kommentarer,
  historik och interna anteckningar.
- Kan granska tidigare beslut för samma bilmodell.
- Ser övergripande statistik enligt föreslagen
  dataavgränsning.
- Ser inte statistik uppdelad per handläggare.
- Ser endast sina egna notiser.

#### Teamledare

- Ser samtliga ärenden från alla verkstäder.
- Ser ärendeinformation, bilder, beslut,
  historik och interna anteckningar.
- Ser vilken handläggare som ansvarar för ärendet.
- Har tillgång till övergripande statistik och
  statistik per handläggare.
- Får inte ändra handläggarens motivering.
- Ser endast sina egna notiser.

### Statistik och behörighet

| Statistik | Servicerådgivare | Handläggare | Teamledare |
|---|---|---|---|
| Genomsnittlig beslutstid | Nej | Ja | Ja |
| Andel beslut inom två arbetsdagar | Nej | Ja | Ja |
| Antal ärenden per verkstad | Nej | Ja | Ja |
| Återkommande fel per bilmodell | Nej | Ja | Ja |
| Andel godkända ärenden | Nej | Ja | Ja |
| Statistik per ärendetyp | Nej | Ja | Ja |
| Beslutstid per handläggare | Nej | Nej | Ja |

Handläggarens tillgång till övergripande statistik
är en föreslagen behörighetsfördelning. Den exakta
omfattningen behöver bekräftas av kunden.

### Beräkning av statistik

- Ett dygn måndag–fredag räknas som en arbetsdag.
  Lördagar och söndagar räknas inte. Helgdagar som
  infaller på en vardag räknas som arbetsdagar.
- Utkast ingår inte i statistiken.
- Ärenden räknas som samma fel när bilmodell och
  felbeskrivning är likadana.
- Andel godkända ärenden beräknas genom att
  dividera antal slutgiltigt godkända ärenden
  med totalt antal slutgiltigt beslutade ärenden.
- Delvis godkända och avslagna ärenden redovisas
  separat.
- Statistik per ärendetyp delas upp i garanti
  och goodwill.
- Statistiken per ärendetyp visar antal ärenden,
  beslutsutfall och andel godkända ärenden.

### Behörighetskontroll

- Behörigheter kontrolleras i backend.
- Dataåtkomst kontrolleras för varje enskilt ärende.
- Servicerådgivare får endast komma åt den egna
  verkstadens ärenden.
- Interna anteckningar får inte visas för
  servicerådgivare, inte heller via historiken.
- Beslut som omfattas av beloppsgränsen kräver
  teamledarens godkännande.
- Teamledaren får inte ändra handläggarens motivering.
- Statistik per handläggare får endast visas
  för teamledaren.
- Inskickade ärenden får inte raderas.

## 5. Mätvärden

### Mätvärde 1 – Genomsnittlig beslutstid

- Syfte: Mäta hur lång tid det tar att fatta beslut.
- Mätning: Tiden från inskickat ärende till slutgiltigt beslut.
- Väntetid hos verkstaden vid komplettering räknas bort.
- Enhet: Arbetsdagar.
- Kundens tidsmål: Beslut inom två arbetsdagar.
- Datakälla: WarrantyCase, Decision och CaseHistory.
- SubmittedAt används som starttid.
- FinalizedAt används som sluttid.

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

Om inga slutgiltigt beslutade ärenden finns visas
att underlag för beräkning saknas.