# Kundfrågor – Polestar



## Syfte



Syftet med frågorna är att förstå kundens behov,

ärendeflödet, behörigheter och funktionella krav.



## Mina kundfrågor

### KF-01 – Utkast

**Fråga:** Ska verkstaden kunna spara ett ärende som
utkast innan det skickas in?

**Svar:** Ja, utkast är bra eftersom verkstaden ofta
samlar information under dagen.

**Påverkan på lösningen:** Systemet behöver stöd för
att skapa, spara och redigera utkast innan ärendet
skickas till Polestar.

### KF-02 – Dubbletter

**Fråga:** Hur ska systemet hantera flera ärenden som
gäller samma bil och samma fel?

**Svar:** Visa en varning om det redan finns ett öppet
ärende på samma chassinummer. Inget stopp.

**Påverkan på lösningen:** Systemet ska kontrollera
om det finns öppna ärenden med samma chassinummer.
Användaren får en varning men kan fortsätta skapa
ärendet.

### KF-03 – Notiser

**Fråga:** Ska användarna få en notis i systemet när
ett ärende uppdateras eller får ett beslut?

**Svar:** En notislista i appen räcker. Ingen e-post
i första versionen.

**Påverkan på lösningen:** Systemet behöver en
notisfunktion i användargränssnittet. E-postnotiser
ingår inte i första versionen.

### KF-04 – Beloppsgräns

**Fråga:** Finns det en beloppsgräns för vilka ärenden
en handläggare får godkänna utan teamledarens
godkännande?

**Svar:** Ja, över 20 000 kr krävs teamledarens
godkännande.

**Påverkan på lösningen:** Ärenden som omfattas av
beloppsgränsen måste gå vidare till teamledaren innan
ett slutgiltigt beslut kan fattas. Exakt vilket belopp
gränsen baseras på behöver förtydligas.

### KF-05 – Överlämning av ärenden

**Fråga:** Ska handläggaren kunna överlämna ett
pågående ärende till en annan handläggare vid
exempelvis sjukdom eller semester?

**Svar:** Ja, teamledaren kan flytta ett ärende till
en annan handläggare.

**Påverkan på lösningen:** Teamledaren behöver
behörighet att ändra vilken handläggare som ansvarar
för ett ärende.

### KF-06 – Sökning och filtrering

**Fråga:** Ska systemet ha en funktion för att söka
och filtrera ärenden? Vilka sök- och
filtreringsalternativ behövs?

**Svar:** Ja, sök på chassinummer och filtrera på
status, typ, verkstad och datum.

**Påverkan på lösningen:** Ärendelistan och API:et
behöver stöd för sökning och filtrering. Resultaten
måste begränsas enligt användarens behörigheter.

## Övriga kundfrågor

Nedan sammanfattas kundens svar på frågor från
övriga studenter som påverkar lösningen.

| ID | Område | Kundens svar | Påverkan på lösningen |
|---|---|---|---|
| KF-07 | Behörighet | Verkstaden ser sina egna ärenden. Handläggaren beslutar. Teamledaren ser allt. | Rollbaserad behörighet och dataavgränsning per verkstad. |
| KF-08 | Obligatoriska fält | Chassinummer, mätarställning, felbeskrivning, uppskattad kostnad och ärendetyp. | Validering i frontend och backend vid inskickning. Bilder är valfria. |
| KF-09 | Beslut | Godkänt, delvis godkänt med belopp eller avslaget. Motivering är obligatorisk fritext. | Beslutsfunktion med obligatorisk motivering. |
| KF-10 | Komplettering | Ärendet skickas tillbaka till verkstaden. Väntetiden räknas inte i beslutstiden. | Status för komplettering och registrering av väntetid. |
| KF-11 | Prioritering | Skapa ärende, besluta med motivering och se beslutstid. | Dessa funktioner prioriteras som Must. |
| KF-12 | Säkerhet | Verkstäder får inte se andra verkstäders ärenden. Beslut får inte ändras utan att det syns. | Behörighetskontroller, historik och säkerhetstester. |
| KF-13 | Beslutstid | Från inskickning till beslut minus tiden hos verkstaden. Målet är två arbetsdagar. | Beräkning och uppföljning av aktiv beslutstid. |
| KF-14 | Ärendekö | Gemensam kö, äldst först. Bilar som står kvar på verkstaden prioriteras. | Sortering efter prioritet och inskickningsdatum. |
| KF-15 | Ärendetyp | Verkstaden föreslår typ, handläggaren bestämmer. | Handläggaren kan fastställa ärendetypen. |
| KF-16 | Goodwill | Riktlinjen är att bilen är yngre än fem år och har gått under 100 000 km. | Stöd för bedömning av goodwill utan automatiskt avslag. |
| KF-17 | Statistik | Samma fel på samma modell, antal ärenden per verkstad och beslutstid. | Statistikfunktion och behov av information om bilmodell. |
| KF-18 | Ärendestatus | Utkast, Inskickat, Behöver mer information, Väntar på teamledare och Beslutat. | Definierade statusar och kontrollerade statusövergångar. |
| KF-19 | Invändningar | Verkstaden kan kommentera ett beslut. Nytt beslut kräver nytt eller återöppnat ärende. | Kommentarstråd och kontrollerad återöppning. |
| KF-20 | Redigering | Endast utkast och ärenden som behöver kompletteras får ändras. Inskickade ärenden får inte tas bort. | Statusbaserade regler för redigering och borttagning. |
| KF-21 | Konton | Seedade konton räcker i första versionen. | Fördefinierade testkonton för användarrollerna. |
| KF-22 | Verkstadens ärenden | Alla på samma verkstad ser verkstadens ärenden. | Användare kopplas till en verkstad. |
| KF-23 | Interna anteckningar | Verkstaden får inte se interna anteckningar. | Separat åtkomstkontroll för interna anteckningar. |
| KF-24 | Teamledarens beslut | Teamledaren godkänner eller avslår stora belopp men ändrar inte handläggarens motivering. | Separat godkännandefunktion för teamledaren. |
| KF-25 | Kommunikation | Kommentarstråd räcker. Ingen realtidschatt. | Kommentarer kopplade till ärendet. |
| KF-26 | Tidigare beslut | Handläggaren ska kunna se tidigare beslut för samma bilmodell. | Sökning bland tidigare beslut. |
| KF-27 | Återöppning | Handläggaren kan öppna ett beslutat ärende igen om ny information kommer. | Återöppning registreras i historiken. |

## Förtydligande från kunden

Kunden förtydligade den 7 december att:

- Endast teamledaren får se beslutstid per handläggare.
- Handläggare får inte se varandras siffror.
- Verkstäder får inte se någon statistik.

Detta ska framgå av systemets behörighetsmatris
och verifieras genom säkerhetstester.