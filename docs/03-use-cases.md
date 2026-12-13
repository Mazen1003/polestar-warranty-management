# Use Cases

## Use case-diagram

```mermaid
flowchart LR
    S[Servicerådgivare]
    H[Handläggare]
    T[Teamledare]

    subgraph System["Garanti- och goodwillärenden"]
        UC01([UC-01 Logga in])
        UC02([UC-02 Skapa och skicka in ärende])
        UC03([UC-03 Hantera ärendekö])
        UC04([UC-04 Komplettera ärende])
        UC05([UC-05 Fatta beslut])
        UC06([UC-06 Godkänna stora belopp])
        UC07([UC-07 Följa ärende och historik])
        UC08([UC-08 Visa statistik])
    end

    S --- UC01
    S --- UC02
    S --- UC04
    S --- UC07

    H --- UC01
    H --- UC03
    H --- UC04
    H --- UC05
    H --- UC07
    H --- UC08

    T --- UC01
    T --- UC03
    T --- UC06
    T --- UC07
    T --- UC08
```

---

## UC-01 – Logga in

### Aktör

Servicerådgivare, handläggare och teamledare.

### Förvillkor

- Användaren har ett befintligt konto.

### Huvudflöde

1. Användaren öppnar inloggningssidan.
2. Användaren anger sina inloggningsuppgifter.
3. Systemet kontrollerar uppgifterna.
4. Användaren loggas in.
5. Systemet visar funktioner enligt användarens roll.

### Alternativa flöden

- Användaren avbryter inloggningen.

### Felflöden

- Felaktiga inloggningsuppgifter nekas.
- En användare som inte är inloggad nekas
  åtkomst till skyddade funktioner.

---

## UC-02 – Skapa och skicka in ärende

### Aktör

Servicerådgivare.

### Förvillkor

- Användaren är inloggad som servicerådgivare.

### Huvudflöde

1. Servicerådgivaren väljer att skapa ett ärende.
2. Servicerådgivaren anger chassinummer,
   mätarställning, felbeskrivning och uppskattad kostnad.
3. Servicerådgivaren väljer garanti eller goodwill.
4. Servicerådgivaren anger om bilen står kvar
   på verkstaden.
5. Systemet kontrollerar de obligatoriska uppgifterna.
6. Servicerådgivaren skickar in ärendet.
7. Ärendet får status Inskickat.

### Alternativa flöden

- Servicerådgivaren sparar ärendet som utkast.
- Servicerådgivaren redigerar ett befintligt utkast.
- Systemet visar en varning om ett öppet ärende
  med samma chassinummer finns. Servicerådgivaren
  kan ändå fortsätta.
- Servicerådgivaren kan bifoga bilder för att
  dokumentera felet. Bilder är valfria och
  ärendet kan skickas in utan bilder.

### Felflöden

- Obligatoriska uppgifter saknas vid inskickning.
- En obehörig användare försöker skapa ett ärende.

---

## UC-03 – Hantera ärendekö

### Aktör

Handläggare och teamledare.

### Förvillkor

- Användaren är inloggad som handläggare
  eller teamledare.

### Huvudflöde

1. Handläggaren öppnar den gemensamma ärendekön.
2. Systemet visar inskickade ärenden.
3. Ärenden där bilen står kvar på verkstaden
   prioriteras.
4. Ärendena sorteras med äldst först inom
   respektive prioritetsgrupp.
5. Handläggaren tar ett ärende från kön.
6. Handläggaren granskar ärendet.

### Alternativa flöden

- Handläggaren söker på chassinummer.
- Handläggaren filtrerar på status, typ,
  verkstad eller datum.
- Teamledaren omfördelar ett ärende till en
  annan handläggare. Ändringen registreras
  i historiken.

### Felflöden

- En servicerådgivare försöker komma åt
  handläggarnas gemensamma ärendekö.
- En obehörig användare försöker omfördela
  ett ärende.

---

## UC-04 – Begära och lämna komplettering

### Aktör

Handläggare och servicerådgivare.

### Förvillkor

- Ärendet har skickats in.

### Huvudflöde

1. Handläggaren granskar ärendet.
2. Handläggaren begär kompletterande information.
3. Ärendet får status Behöver mer information.
4. Ärendet skickas tillbaka till verkstaden.
5. Servicerådgivaren kompletterar informationen.
6. Servicerådgivaren skickar tillbaka ärendet.
7. Handläggaren fortsätter granskningen.
8. Tiden som ärendet väntat hos verkstaden
   räknas inte med i beslutstiden.

### Alternativa flöden

- Handläggaren begär ytterligare komplettering.

### Felflöden

- Servicerådgivaren försöker komplettera
  en annan verkstads ärende.
- Servicerådgivaren försöker redigera ett ärende
  som varken är ett utkast eller behöver
  kompletteras.

---

## UC-05 – Fatta beslut

### Aktör

Handläggare.

### Förvillkor

- Användaren är inloggad som handläggare.
- Ärendet har skickats in.

### Huvudflöde

1. Handläggaren granskar ärendet.
2. Handläggaren fastställer om ärendet gäller
   garanti eller goodwill.
3. Handläggaren väljer ett beslut:
   - Godkänt
   - Delvis godkänt
   - Avslaget
4. Handläggaren skriver en motivering i fritext.
5. Handläggaren sparar beslutet.
6. Systemet registrerar vem som fattade beslutet
   och när.
7. Ärendet får status Beslutat om teamledarens
   godkännande inte krävs.

### Alternativa flöden

- Vid delvis godkänt anges ett belopp.
- Vid goodwill använder handläggaren riktlinjen
  att bilen är yngre än fem år och har gått
  under 100 000 km.
- Bilens ålder beräknas utifrån datumet för
  första registrering.
- Handläggaren granskar tidigare beslut för
  samma bilmodell.
- Föreslaget godkänt belopp över 20 000 kr kräver
  teamledarens godkännande. Ärendet får status
  Väntar på teamledare.
- Ett föreslaget godkänt belopp på exakt
  20 000 kr kräver inte teamledarens godkännande.
- Handläggaren kan återöppna ett beslutat ärende
  för en ny bedömning. Tidigare beslut och
  historik bevaras.
- Systemet registrerar vem som återöppnade
  ärendet och när.

**Förtydligande:** Att beloppsgränsen gäller det
föreslagna godkända beloppet är en föreslagen
tolkning som behöver bekräftas av kunden.

### Felflöden

- Handläggaren försöker spara ett beslut
  utan motivering.
- En servicerådgivare försöker fatta ett beslut.
- Handläggaren försöker slutföra ett beslut med
  ett föreslaget godkänt belopp över 20 000 kr
  utan teamledarens godkännande.

---

## UC-06 – Godkänna stora belopp

### Aktör

Teamledare.

### Förvillkor

- Användaren är inloggad som teamledare.
- Ärendet har status Väntar på teamledare.

### Huvudflöde

1. Teamledaren öppnar ärendet.
2. Teamledaren granskar beloppet och
   handläggarens motivering.
3. Teamledaren godkänner beloppet.
4. Systemet registrerar godkännandet.
5. Ärendet får status Beslutat.

### Alternativa flöden

- Teamledaren avslår beloppet.
- Avslaget registreras i historiken.
- Ärendet återgår till handläggaren för en ny
  bedömning med status Inskickat.
- Handläggarens tidigare beslut och motivering
  bevaras.

**Förtydligande:** Hanteringen där ärendet återgår
till handläggaren vid teamledarens avslag är en
föreslagen verksamhetsregel som behöver bekräftas
av kunden.

### Felflöden

- En obehörig användare försöker godkänna
  eller avslå beloppet.
- Teamledaren försöker ändra handläggarens
  motivering.

---

## UC-07 – Följa ärende och historik

### Aktör

Servicerådgivare, handläggare och teamledare.

### Förvillkor

- Användaren är inloggad.
- Användaren har behörighet att se ärendet.

### Huvudflöde

1. Användaren öppnar ärendelistan.
2. Användaren väljer ett ärende.
3. Systemet visar aktuell status och historik
   enligt användarens behörighet.
4. Användaren kan läsa beslutet och motiveringen
   när ärendet har beslutats.

### Alternativa flöden

- Användaren söker på chassinummer.
- Användaren filtrerar på status, typ,
  verkstad eller datum.
- Verkstaden och handläggaren skriver kommentarer
  i ärendets kommentarstråd.
- Servicerådgivaren kan kommentera ett ärende
  vid missnöje med ett beslut.
- Handläggaren skriver interna anteckningar
  som inte visas för verkstaden.
- Handläggaren öppnar ett beslutat ärende igen
  om ny information tillkommer, enligt UC-05.
- Återöppningen registreras i historiken.
- Användaren läser notiser i applikationens
  notislista.

### Felflöden

- En servicerådgivare försöker öppna en annan
  verkstads ärende.
- En servicerådgivare försöker läsa interna
  anteckningar.
- En användare försöker ta bort ett ärende
  som redan har skickats in.
- En användare försöker ändra ett beslut
  utan att ändringen registreras i historiken.

---

## UC-08 – Visa statistik

### Aktör

Handläggare och teamledare.

### Förvillkor

- Användaren är inloggad som handläggare
  eller teamledare.

### Huvudflöde

1. Användaren öppnar statistikvyn.
2. Systemet kontrollerar användarens behörighet.
3. Systemet beräknar beslutstiden från
   inskickning till slutgiltigt beslut.
4. Tiden som ärendet väntat hos verkstaden
   räknas bort.
5. Systemet visar beslutstiden i förhållande
   till målet på två arbetsdagar.
6. Systemet visar statistik enligt
   användarens behörighet.

### Alternativa flöden

- Användaren visar antal ärenden per verkstad.
- Användaren granskar återkommande fel
  per bilmodell.
- Användaren visar andel godkända ärenden.
- Användaren visar statistik uppdelad på
  garanti och goodwill.
- Användaren visar andel ärenden beslutade
  inom två arbetsdagar.
- Teamledaren visar beslutstid per handläggare.
- Handläggaren kan visa övergripande statistik,
  men inte statistik per handläggare.
- Om inga slutgiltigt beslutade ärenden finns
  visar systemet att underlag för beräkning saknas.

**Förtydligande:** Handläggarens tillgång till
övergripande statistik är en föreslagen
behörighetsfördelning. Den exakta omfattningen
behöver bekräftas av kunden.

### Felflöden

- En servicerådgivare försöker komma åt statistik.
- En handläggare försöker komma åt statistik
  per handläggare.
- En obehörig användare försöker komma åt
  skyddad statistik.