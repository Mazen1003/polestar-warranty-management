# Kundfrågor – Polestar

## Mina kundfrågor

### KF-01 – Utkast

**Fråga:** Ska verkstaden kunna spara ett ärende som
utkast innan det skickas in?

**Svar:** Ja, utkast är bra: verkstaden samlar ofta
information under dagen.

**Påverkan på lösningen:** Verkstaden ska kunna
spara och redigera ärenden som utkast.

### KF-02 – Dubbletter

**Fråga:** Hur ska systemet hantera flera ärenden
som gäller samma bil och samma fel?

**Svar:** Visa en varning om det redan finns ett
öppet ärende på samma chassinummer. Inget stopp.

**Påverkan på lösningen:** Systemet ska visa en
varning vid öppna ärenden med samma chassinummer,
men inte förhindra att ett nytt ärende skapas.

### KF-03 – Notiser

**Fråga:** Ska användarna få en notis i systemet
när ett ärende uppdateras eller får ett beslut?

**Svar:** En notislista i appen räcker.
Ingen e-post i första versionen.

**Påverkan på lösningen:** Systemet ska ha en
notislista. E-postnotiser ingår inte.

### KF-04 – Beloppsgräns

**Fråga:** Finns det en beloppsgräns för vilka
ärenden en handläggare får godkänna utan
teamledarens godkännande?

**Svar:** Ja: över 20 000 kr krävs teamledarens
godkännande.

**Påverkan på lösningen:** Belopp över 20 000 kr
kräver godkännande från teamledaren.

### KF-05 – Omfördelning av ärenden

**Fråga:** Ska handläggaren kunna överlämna ett
pågående ärende till en annan handläggare vid
exempelvis sjukdom eller semester?

**Svar:** Ja, teamledaren kan flytta ett ärende
till en annan handläggare.

**Påverkan på lösningen:** Teamledaren ska kunna
omfördela ärenden mellan handläggare.

### KF-06 – Sökning och filtrering

**Fråga:** Ska systemet ha en funktion för att
söka och filtrera ärenden? Vilka sök- och
filtreringsalternativ behövs?

**Svar:** Ja: sök på chassinummer, filtrera på
status, typ, verkstad och datum.

**Påverkan på lösningen:** Ärendelistan ska ha
sökning på chassinummer och filtrering på
status, typ, verkstad och datum.

## Övriga kundfrågor

### Sacads frågor

| ID | Fråga | Kundens svar | Påverkan på lösningen |
|---|---|---|---|
| KF-07 | Vad får respektive roll göra? | Verkstaden skapar ärenden och ser sina egna. Handläggaren beslutar. Teamledaren ser allt, godkänner stora belopp och följer statistiken. | Tre användarroller med olika behörigheter. |
| KF-08 | Vilken information är obligatorisk? | Chassinummer, mätarställning, felbeskrivning, uppskattad kostnad och typ. Bilder är bra att ha. | Ärendeformulär med obligatoriska fält. |
| KF-09 | Vilka beslut kan handläggaren fatta? | Godkänt, Delvis godkänt med belopp eller Avslaget. Motivering är obligatorisk fritext. | Tre beslutsalternativ och obligatorisk motivering. |
| KF-10 | Hur hanteras komplettering? | Ärendet skickas tillbaka till verkstaden. Väntetiden räknas inte i beslutstiden. | Kompletteringsfunktion och exkludering av väntetid. |
| KF-11 | Vad är viktigast i första versionen? | Skapa ärende, besluta med motivering och se beslutstiden. Betalningar och bilägarens inloggning ingår inte. | Huvudfunktionerna prioriteras som Must. |
| KF-12 | Vad får aldrig hända i systemet? | Verkstäder får inte se andra verkstäders ärenden. Beslut får inte ändras utan att det syns. Spara vem och när. | Behörighetskontroller och ärendehistorik. |
| KF-13 | Hur ska beslutstiden mätas? | Från inskickning till beslut, minus tiden hos verkstaden. Målet är två arbetsdagar. | Beräkning och uppföljning av beslutstid. |
| KF-14 | Hur får handläggarna sina ärenden? | Gemensam kö, äldst först. Ärenden där bilen står kvar på verkstaden prioriteras. | Gemensam och prioriterad ärendekö. |
| KF-15 | Vem bestämmer ärendetyp och vilka goodwillregler gäller? | Verkstaden föreslår typ, handläggaren bestämmer. Goodwill: bilen är yngre än fem år och har gått under 100 000 km. | Handläggaren fastställer ärendetypen med stöd av goodwillriktlinjerna. |
| KF-16 | Vilka mönster ska kunna visas? | Samma fel på samma modell, antal ärenden per verkstad och beslutstid. | Statistik över ärenden, bilmodeller, verkstäder och beslutstider. |

### Qassems frågor

| ID | Fråga | Kundens svar | Påverkan på lösningen |
|---|---|---|---|
| KF-17 | Vilka steg går ett ärende igenom? | Utkast, Inskickat, Behöver mer information, Beslutat. Över 20 000 kr: Väntar på teamledare innan Beslutat. | Fem ärendestatusar. |
| KF-18 | Vad händer om verkstaden inte håller med om beslutet? | Verkstaden kan kommentera. Ett nytt beslut kräver ett nytt eller återöppnat ärende. | Kommentarstråd och återöppning av ärenden. |
| KF-19 | Får verkstaden ändra eller ta bort inskickade ärenden? | Ändring tillåts endast som utkast eller vid komplettering. Inskickade ärenden får aldrig tas bort. | Regler för redigering och borttagning. |
| KF-20 | Vem skapar användarkonton? | En administratör hos Polestar. Seedade konton räcker i första versionen. | Seedade användarkonton. |
| KF-21 | Ser alla på samma verkstad varandras ärenden? | Ja, alla på samma verkstad ser verkstadens ärenden. | Användare kopplas till respektive verkstad. |
| KF-22 | Får verkstaden se interna kommentarer? | Nej, handläggarnas interna anteckningar ska inte visas för verkstaden. | Behörighetskontroll för interna anteckningar. |
| KF-23 | Får teamledaren ändra handläggarens beslut? | Teamledaren godkänner eller avslår stora belopp men ändrar inte handläggarens motivering. | Teamledaren hanterar stora belopp utan att ändra handläggarens motivering. |
| KF-24 | Ska verkstaden och handläggaren kunna chatta? | En kommentarstråd räcker. Ingen realtidschatt behövs. | Kommentarstråd i ärendet. |
| KF-25 | Ska handläggaren kunna se tidigare beslut? | Ja, tidigare beslut för samma bilmodell är till stor hjälp. | Tillgång till tidigare beslut för samma bilmodell. |
| KF-26 | Ska ett beslutat ärende kunna öppnas igen? | Ja, handläggaren kan öppna det igen om ny information kommer. Det ska synas i historiken. | Återöppning av ärenden med registrering i historiken. |

## Kundens förtydligande

**Svar:**

- Endast teamledaren får se beslutstid per handläggare.
- Handläggare får inte se varandras siffror.
- Verkstäder får inte se någon statistik.

**Påverkan på lösningen:** Dessa behörigheter ska
framgå av behörighetsmatrisen.

## Källa

Learnpoint – Case: Polestar, kundfrågor och svar.
