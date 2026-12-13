# Design och klickbar prototyp

## Skisser

Skisserna visar en förenklad struktur av systemets fem huvudvyer.

De har tagits fram i Excalidraw med stöd av AI utifrån den befintliga designen och kundens krav.

### 01 – Inloggning

![Inloggning](sketches/01-inloggning.excalidraw.png)

### 02 – Ärendelista

![Ärendelista](sketches/02-arendelista.excalidraw.png)

### 03 – Skapa ärende

![Skapa ärende](sketches/03-skapa-arende.excalidraw.png)

### 04 – Ärendedetaljer

![Ärendedetaljer](sketches/04-arendedetaljer.excalidraw.png)

### 05 – Statistik

![Statistik](sketches/05-statistik.excalidraw.png)

---

## Wireframes

Wireframes har skapats i Figma utifrån kundens krav

och systemets user stories.

### 01 – Inloggning

![Inloggning](<wireframes/01 – Inloggning.png>)

### 02A – Ärendelista / Servicerådgivare

![Ärendelista servicerådgivare](<wireframes/02A – Ärendelista – Servicerådgivare.png>)

### 02B – Ärendekö / Handläggare

![Ärendekö handläggare](<wireframes/02B – Ärendekö – Handläggare.png>)

### 02C – Ärendelista / Teamledare

![Ärendelista teamledare](<wireframes/02C – Ärendelista – Teamledare.png>)

### 03 – Skapa ärende

![Skapa ärende](<wireframes/03 – Skapa ärende.png>)

### 03B – Sparat utkast

![Sparat utkast](<wireframes/03B – Sparat utkast.png>)

### 04A – Ärendedetaljer / Inskickat

![Inskickat ärende](<wireframes/04A – Ärendedetaljer – Inskickat.png>)

### 04B – Komplettera ärende

![Komplettera ärende](<wireframes/04B – Komplettera ärende.png>)

### 04C – Beslut och historik

![Beslut och historik](<wireframes/04C – Beslut och historik.png>)

### 04D – Fatta beslut / Handläggare

![Fatta beslut](wireframes/04D-fatta-beslut-handlaggare.png)

### 04E – Stort belopp / Handläggare

![Stort belopp](wireframes/04E-stort-belopp-handlaggare.png)

### 04F – Begär komplettering

![Begär komplettering](<wireframes/04F – Begär komplettering.png>)

### 04G – Komplettering begärd

![Komplettering begärd](<wireframes/04G – Komplettering begärd.png>)

### 04H – Beslut registrerat

![Beslut registrerat](<wireframes/04H – Beslut registrerat.png>)

### 04I – Väntar på teamledare

![Väntar på teamledare](<wireframes/04I – Väntar på teamledare.png>)

### 04J – Godkänna stora belopp

![Godkänna stora belopp](<wireframes/04J – Godkänna stora belopp.png>)

### 04K – Belopp godkänt

![Belopp godkänt](<wireframes/04K – Belopp godkänt.png>)

### 04L – Belopp avslaget

![Belopp avslaget](<wireframes/04L – Belopp avslaget.png>)

### 05 – Statistik

![Statistik](<wireframes/05 – Statistik.png>)

### 05B – Statistik / Handläggare

![Övergripande statistik för handläggare](wireframes/05B-statistik-handlaggare.png)

### 06 – Notiser

![Notiser](<wireframes/06 – Notiser.png>)

---

## Spårbarhet – Vyer och use cases

| Vy | Use case |
|---|---|
| 01 – Inloggning | UC-01 |
| 02A – Ärendelista / Servicerådgivare | UC-07 |
| 02B – Ärendekö / Handläggare | UC-03, UC-07, UC-08 |
| 02C – Ärendelista / Teamledare | UC-03, UC-07 |
| 03 – Skapa ärende | UC-02 |
| 03B – Sparat utkast | UC-02 |
| 04A – Ärendedetaljer / Inskickat | UC-07 |
| 04B – Komplettera ärende | UC-04 |
| 04C – Beslut och historik | UC-07 |
| 04D – Fatta beslut / Handläggare | UC-05 |
| 04E – Stort belopp / Handläggare | UC-05, UC-06 |
| 04F – Begär komplettering | UC-04 |
| 04G – Komplettering begärd | UC-04 |
| 04H – Beslut registrerat | UC-05 |
| 04I – Väntar på teamledare | UC-06 |
| 04J – Godkänna stora belopp | UC-06 |
| 04K – Belopp godkänt | UC-06 |
| 04L – Belopp avslaget | UC-06 |
| 05 – Statistik / Teamledare | UC-08 |
| 05B – Statistik / Handläggare | UC-08 |
| 06 – Notiser | UC-07 |

## Spårbarhet – User stories och vyer

### EP-01 – Inloggning och behörighet

| ID | User story | Vy |
|---|---|---|
| US-1.1 | Inloggning | 01 |
| US-1.2 | Behörighet | 01, 02A, 02B, 02C, 04C, 05, 05B |

### EP-02 – Ärendehantering

| ID | User story | Vy |
|---|---|---|
| US-2.1 | Skapa utkast | 03, 03B |
| US-2.2 | Skicka in ärende | 03, 04A |
| US-2.3 | Följa ärende och historik | 04A, 04C, 04H, 04K, 04L |
| US-2.4 | Varning för dubbletter | 03 |
| US-2.5 | Sökning och filtrering | 02A, 02B, 02C |
| US-2.6 | Notiser | 06 |
| US-2.7 | Kommentarer | 04A, 04C, 04D |
| US-2.8 | Bifoga bilder | 03, 04A, 04B |

### EP-03 – Handläggning, beslut och statistik

| ID | User story | Vy |
|---|---|---|
| US-3.1 | Ärendekö | 02B |
| US-3.2 | Komplettering | 04B, 04F, 04G |
| US-3.3 | Fatta beslut | 03, 04D, 04E, 04H |
| US-3.4 | Godkänna stora belopp | 04E, 04I, 04J, 04K, 04L |
| US-3.5 | Beslutstid och statistik | 02B, 05, 05B |
| US-3.6 | Återöppna ärende | 04H, 04D |
| US-3.7 | Omfördela ärende | 02C |
| US-3.8 | Visa tidigare beslut | 04D |

### Missbruksberättelser

| ID | Missbruksberättelse | Berörda vyer |
|---|---|---|
| MB-1 | Obehörig åtkomst till ärenden | 02A, 04A |
| MB-2 | Ändra beslut och historik | 04C, 04D, 04J |
| MB-3 | Obehörig åtkomst till statistik | 02A, 05, 05B |

Missbruksberättelsernas behörighetskontroller implementeras i backend. Wireframes visar vilka vyer som berörs.

### Kompletteringar av designen

Efter lärarens feedback har 11 befintliga wireframes uppdaterats och en separat statistikvy för handläggare lagts till. Totalt finns 21 wireframes och fem skisser.

| Story | Komplettering |
|---|---|
| US-2.7 | Kommentarstråd och fält för interna anteckningar. |
| US-2.8 | Knappar för valfria bilder vid skapande och komplettering. |
| US-3.3 | Bilmodell, första registreringsdatum, goodwillriktlinje och föreslaget godkänt belopp. |
| US-3.4 | Beloppsgräns och föreslagen återgång till handläggaren vid avslag. |
| US-3.5 | Andel godkända, statistik per typ, verkstad och bilmodell samt separat statistikvy för handläggare. |
| US-3.6 | Knapp för återöppning i handläggarens beslutade ärende. |
| US-3.7 | Fält och knapp för omfördelning i teamledarens ärendelista. |
| US-3.8 | Knapp för tidigare beslut för samma bilmodell. |

Prototypen demonstrerar huvudflöden och navigering. Kommentarer, bilduppladdning, omfördelning och tidigare beslut visas som gränssnittselement utan separata klickbara resultatflöden. Återöppning demonstreras genom navigering tillbaka till handläggningen; faktisk statusändring, historik och behörighetskontroller implementeras i backend.

Beloppsgränsens beräkningsgrund, hanteringen vid teamledarens avslag och handläggarens tillgång till övergripande statistik är föreslagna regler som behöver bekräftas av kunden. Registreringsdatum och bilmodell visas som föreslagna inmatningsfält för att stödja domänmodellen och goodwillbedömningen. Exempelvärden är fiktiva.

---

## Klickbar prototyp

Prototypen visar huvudflödet för tre användarroller:

### Servicerådgivare

Inloggning, ärendelista, skapa ärende, spara utkast, skicka in ärende, komplettering samt visa beslut och historik.

### Handläggare

Inloggning, ärendekö, granska ärende, begära komplettering, fatta beslut och skicka stora belopp till teamledaren för godkännande. Prototypen innehåller också navigering för återöppning och en separat vy för föreslagen övergripande statistik utan siffror per handläggare.

### Teamledare

Inloggning, ärendelista, granska stora belopp, godkänna eller avslå belopp samt visa statistik.

## Länkar

- [Wireframes i Figma](https://www.figma.com/design/r36s3gveTC5tU7ZDNFCN0A/Warranty---Goodwill-Management)

- [Klickbar prototyp](https://www.figma.com/proto/r36s3gveTC5tU7ZDNFCN0A/Warranty---Goodwill-Management?node-id=2-6&t=UGBQ76EQxNgV9XrM-0&scaling=min-zoom&content-scaling=fixed&page-id=0%3A1&starting-point-node-id=2%3A6)

- [Use cases](../03-use-cases.md)

- [User stories](../04-user-stories.md)

- [Teknisk plan](../06-teknisk-plan.md)
