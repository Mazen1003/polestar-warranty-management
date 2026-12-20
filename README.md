# Polestar – Warranty & Goodwill Management



## Projektbeskrivning



En webbapplikation för hantering av garanti- och

goodwillärenden mellan verkstäder, handläggare

och teamledare.



Projektet är ett fiktivt utbildningscase och är

inte beställt av Polestar.



## Driftsatt app

**https://warranty-goodwill-case.onrender.com**

Appen körs på Renders gratisnivå och går i viloläge efter 15 minuter utan besök. Det första besöket kan därför ta ungefär en minut.

Alla testkonton är påhittade och har lösenordet `TestTest123`.

| E-postadress | Roll | Verkstad |
|---|---|---|
| radgivare.a@example.com | Servicerådgivare | Verkstad A |
| radgivare.b@example.com | Servicerådgivare | Verkstad B |
| handlaggare@example.com | Handläggare | – |
| teamledare@example.com | Teamledare | – |

**Demovideo:** [Se demovideon](https://backendshare-my.sharepoint.com/:v:/r/personal/mazen_alaminhassan_student_nbi-handelsakademin_se/_layouts/15/stream.aspx?id=%2Fpersonal%2Fmazen_alaminhassan_student_nbi-handelsakademin_se%2FDocuments%2FDemovideo.mp4&share=cQpXArUDWh3ETL6mtR9bnblmEgUDPucfE7muj-PJF8UczkEAbA)

## Dokumentation – Del A



- [Företagsanalys](docs/01-foretaget.md)

- [Kundfrågor](docs/02-kundfragor.md)

- [Use cases](docs/03-use-cases.md)

- [User stories](docs/04-user-stories.md)

- [Design och wireframes](docs/05-design/README.md)

- [Teknisk plan](docs/06-teknisk-plan.md)

- [AI-logg](docs/ai-logg.md)

- [Projektvyer](docs/board/)



## Prototyp



- [Figma – Design](https://www.figma.com/design/r36s3gveTC5tU7ZDNFCN0A/Warranty---Goodwill-Management)

- [Klickbar prototyp](https://www.figma.com/proto/r36s3gveTC5tU7ZDNFCN0A/Warranty---Goodwill-Management?node-id=2-6&starting-point-node-id=2%3A6)



## Projektplanering



- [GitHub Project](https://github.com/users/Mazen1003/projects/2)



## Teknikstack



- C#

- .NET 10

- ASP.NET Core Web API

- React

- Entity Framework Core

- PostgreSQL

- Docker

- GitHub Actions




## Del B – projektstruktur

Backend är uppdelad i fyra projekt:

- `Polestar.Domain`: domänens entiteter och rollnamn.
- `Polestar.Application`: applikationslagret.
- `Polestar.Infrastructure`: EF Core och PostgreSQL.
- `Polestar.Api`: ASP.NET Core Web API.

Därtill finns separata projekt för enhets- och integrationstester samt React-klienten i `client/`.

### Förutsättningar

- .NET 10 SDK
- Node.js 22 eller senare
- Docker Desktop

### Kör allt med Docker Compose

Kopiera `.env.example` till `.env`, välj två egna lösenord och starta:

```powershell
Copy-Item .env.example .env
notepad .env
docker compose up --build
```

Applikationen finns på http://localhost:8080. Logga in med ett av testkontona ovan och värdet i `SEED_PASSWORD`.

### Förbered lokal utveckling (en gång)

Starta bara databasen och spara inställningarna utanför repot. Använd samma lösenord som i `.env`:

```powershell
docker compose up --detach db
dotnet user-secrets set "ConnectionStrings:Polestar" "Host=localhost;Database=polestar;Username=polestar;Password=<POSTGRES_PASSWORD>" --project src/Polestar.Api
dotnet user-secrets set "Seed:Password" "<SEED_PASSWORD>" --project src/Polestar.Api
```

Vid första starten skapas databasen med fiktiva ärenden och samma fyra testkonton som i den driftsatta appen. Lokalt loggar du in med ditt eget `SEED_PASSWORD`.

### Starta API:t

```powershell
dotnet restore Polestar.slnx
dotnet run --project src/Polestar.Api
```

Hälsokontroll: http://localhost:5000/api/health

OpenAPI-beskrivningen exponeras i Development-miljö via `/openapi/v1.json`.

### Starta React-klienten

Öppna en separat terminal:

```powershell
cd client
Copy-Item .env.example .env
npm install
npm run dev
```

Klienten startar på http://localhost:5173. API-adressen kan ändras med `VITE_API_URL` i den lokala `.env`-filen. Lägg inte upp den filen med hemligheter i Git.

### Kör tester

```powershell
dotnet test Polestar.slnx
```

GitHub Actions bygger och testar backend, bygger React-klienten och provkör hela lösningen med Docker Compose vid push och pull request mot `main`.

### Driftsättning

Applikationen körs som en Docker-image på Render med en PostgreSQL-databas. Tjänsterna beskrivs i `render.yaml`, och en ny version driftsätts när GitHub Actions är grön på `main`. Testkontonas lösenord anges som miljövariabel på Render.

**Nuvarande omfattning:** inloggning (US-1.1) samt ärendelista och ärendedetaljer begränsade efter roll och verkstad (US-1.2). Servicerådgivaren kan skapa, redigera och skicka in ärenden (US-2.1 och US-2.2). Handläggaren kan ta ärenden från en prioriterad kö (US-3.1) och ärendets historik visas (US-2.3). Ärenden kan kompletteras (US-3.2), beslutas med motivering (US-3.3) och godkännas av teamledaren vid belopp över 20 000 kr (US-3.4). Beslutstid och statistik visas enligt roll (US-3.5). Verkstaden och handläggaren kan kommentera ärenden, och handläggaren kan skriva interna anteckningar som inte visas för verkstaden (US-2.7). Övriga user stories har prioriteten Should eller Could och är inte implementerade än.
