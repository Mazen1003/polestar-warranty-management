\# 03 – Use Cases



\## Syfte



Dokumentet beskriver hur användarna interagerar med

systemet för garanti- och goodwillärenden.



Användningsfallen baseras på kundens svar.



\## Aktörer



\- Servicerådgivare

\- Handläggare

\- Teamledare



\## Use case-diagram



```mermaid

flowchart LR

&#x20;   S\[Servicerådgivare]

&#x20;   H\[Handläggare]

&#x20;   T\[Teamledare]



&#x20;   subgraph System\["Warranty \& Goodwill Management"]

&#x20;       UC01(\[UC-01 Logga in])

&#x20;       UC02(\[UC-02 Skapa och skicka in ärende])

&#x20;       UC03(\[UC-03 Hantera ärendekö])

&#x20;       UC04(\[UC-04 Komplettera ärende])

&#x20;       UC05(\[UC-05 Fatta beslut])

&#x20;       UC06(\[UC-06 Godkänna stora belopp])

&#x20;       UC07(\[UC-07 Följa ärende och historik])

&#x20;       UC08(\[UC-08 Visa statistik])

&#x20;   end



&#x20;   S --- UC01

&#x20;   S --- UC02

&#x20;   S --- UC04

&#x20;   S --- UC07



&#x20;   H --- UC01

&#x20;   H --- UC03

&#x20;   H --- UC04

&#x20;   H --- UC05

&#x20;   H --- UC07



&#x20;   T --- UC01

&#x20;   T --- UC06

&#x20;   T --- UC07

&#x20;   T --- UC08

```



\---



\## UC-01 – Logga in



\### Aktör



Servicerådgivare, handläggare och teamledare.



\### Förvillkor



\- Användaren har ett befintligt konto.

\- Kontot har en tilldelad roll.



\### Huvudflöde



1\. Användaren öppnar inloggningssidan.

2\. Användaren anger e-postadress och lösenord.

3\. Systemet verifierar inloggningsuppgifterna.

4\. Systemet identifierar användarens roll.

5\. Användaren får tillgång till sin startsida.



\### Alternativa flöden



\- Användaren loggar ut och återgår till

&#x20; inloggningssidan.



\### Felflöden



\- Felaktiga inloggningsuppgifter nekas.

\- En användare utan giltig autentisering

&#x20; får inte tillgång till skyddade funktioner.



\### Eftervillkor



Användaren är autentiserad och har tillgång

till funktioner enligt sin roll.



\---



\## UC-02 – Skapa och skicka in ärende



\### Aktör



Servicerådgivare.



\### Förvillkor



\- Användaren är inloggad som servicerådgivare.

\- Användaren tillhör en verkstad.



\### Huvudflöde



1\. Servicerådgivaren väljer att skapa ett ärende.

2\. Användaren anger chassinummer.

3\. Användaren anger mätarställning.

4\. Användaren beskriver felet.

5\. Användaren anger uppskattad kostnad.

6\. Användaren väljer garanti eller goodwill.

7\. Användaren anger om bilen står kvar på verkstaden.

8\. Systemet validerar uppgifterna.

9\. Användaren skickar in ärendet.

10\. Ärendet får status Inskickat.

11\. Inskickningstid och användare registreras.

12\. Ärendet visas i handläggarnas gemensamma kö.



\### Alternativa flöden



\- Användaren sparar ärendet som utkast och

&#x20; fortsätter vid ett senare tillfälle.

\- Systemet visar en varning om ett öppet

&#x20; ärende med samma chassinummer finns inom

&#x20; användarens behörighetsområde.

\- Användaren kan fortsätta trots varningen.



\### Felflöden



\- Obligatoriska uppgifter saknas.

\- Mätarställningen eller kostnaden är ogiltig.

\- En obehörig användare försöker skapa ärendet.

\- Systemet kan inte spara ärendet och visar

&#x20; ett felmeddelande.



\### Eftervillkor



Ärendet är sparat som utkast eller inskickat

och kopplat till användarens verkstad.



\---



\## UC-03 – Hantera ärendekö



\### Aktör



Handläggare.



\### Förvillkor



\- Användaren är inloggad som handläggare.



\### Huvudflöde



1\. Handläggaren öppnar den gemensamma ärendekön.

2\. Systemet visar tillgängliga inskickade ärenden.

3\. Ärenden där bilen står kvar på verkstaden

&#x20;  prioriteras.

4\. Ärenden sorteras med äldsta först inom

&#x20;  respektive prioritetsgrupp.

5\. Handläggaren väljer ett ärende från kön.

6\. Systemet registrerar ansvarig handläggare.

7\. Handläggaren granskar ärendets uppgifter.



\### Alternativa flöden



\- Handläggaren söker efter ett chassinummer.

\- Handläggaren filtrerar ärenden efter status,

&#x20; typ, verkstad eller datum.

\- Teamledaren omfördelar ett ärende till

&#x20; en annan handläggare.



\### Felflöden



\- Det valda ärendet finns inte längre.

\- Ärendet har redan tagits av en annan

&#x20; handläggare.

\- En obehörig användare försöker öppna kön.



\### Eftervillkor



Ärendet har en ansvarig handläggare.



\---



\## UC-04 – Begära och lämna komplettering



\### Aktörer



Handläggare och servicerådgivare.



\### Förvillkor



\- Ärendet är inskickat.

\- Handläggaren har tillgång till ärendet.



\### Huvudflöde



1\. Handläggaren granskar ärendet.

2\. Handläggaren upptäcker att information saknas.

3\. Handläggaren beskriver vilken information

&#x20;  som behöver kompletteras.

4\. Ärendet får status Behöver mer information.

5\. Systemet registrerar när väntetiden börjar.

6\. Servicerådgivaren öppnar ärendet.

7\. Servicerådgivaren kompletterar informationen.

8\. Servicerådgivaren skickar tillbaka ärendet.

9\. Ärendet får status Inskickat.

10\. Systemet registrerar när väntetiden avslutas.

11\. Handläggaren fortsätter granskningen.



\### Alternativa flöden



\- Handläggaren begär ytterligare komplettering.

\- Verkstaden lämnar information genom

&#x20; ärendets kommentarstråd.



\### Felflöden



\- Handläggaren anger ingen beskrivning av

&#x20; vilken information som saknas.

\- Verkstaden försöker komplettera en annan

&#x20; verkstads ärende.

\- Användaren försöker redigera ett ärende

&#x20; som inte tillåter redigering.



\### Eftervillkor



Ärendet är kompletterat och tillgängligt

för fortsatt granskning.



Väntetiden hos verkstaden räknas inte

med i beslutstiden.



\---



\## UC-05 – Fatta beslut



\### Aktör



Handläggare.



\### Förvillkor



\- Användaren är inloggad som handläggare.

\- Ärendet är inskickat och tilldelat

&#x20; handläggaren.

\- Nödvändig information finns tillgänglig.



\### Huvudflöde



1\. Handläggaren öppnar ärendet.

2\. Handläggaren granskar ärendets information.

3\. Handläggaren fastställer ärendetypen.

4\. Handläggaren väljer ett beslut:

&#x20;  - Godkänt

&#x20;  - Delvis godkänt

&#x20;  - Avslaget

5\. Handläggaren anger godkänt belopp

&#x20;  när det är relevant.

6\. Handläggaren skriver en motivering.

7\. Systemet validerar beslutet.

8\. Systemet sparar beslutet.

9\. Ärendet får status Beslutat om

&#x20;  teamledarens godkännande inte krävs.

10\. Systemet sparar vem som fattade

&#x20;   beslutet och när.



\### Alternativa flöden



\- Vid goodwill använder handläggaren

&#x20; riktlinjen att bilen ska vara yngre

&#x20; än fem år och ha gått under 100 000 km.

\- Handläggaren granskar tidigare beslut

&#x20; för samma bilmodell.

\- Om beloppsgränsen på 20 000 kr överskrids

&#x20; får ärendet status Väntar på teamledare

&#x20; och fortsätter till UC-06.



\### Felflöden



\- Beslutsmotivering saknas.

\- Angivet belopp är ogiltigt.

\- En obehörig användare försöker fatta beslut.

\- Handläggaren försöker kringgå

&#x20; teamledarens godkännande.



\### Eftervillkor



Ärendet är beslutat eller väntar

på teamledarens godkännande.



Beslutet och motiveringen finns i historiken.



\---



\## UC-06 – Godkänna stora belopp



\### Aktör



Teamledare.



\### Förvillkor



\- Användaren är inloggad som teamledare.

\- Ärendet har status Väntar på teamledare.



\### Huvudflöde



1\. Teamledaren öppnar listan över ärenden

&#x20;  som väntar på godkännande.

2\. Teamledaren granskar ärendets information.

3\. Teamledaren läser handläggarens beslut

&#x20;  och motivering.

4\. Teamledaren godkänner beloppet.

5\. Systemet sparar godkännandet.

6\. Ärendet får status Beslutat.

7\. Systemet registrerar användare och tidpunkt.



\### Alternativa flöden



\- Teamledaren avslår det föreslagna beloppet.

\- Teamledarens avslag sparas separat från

&#x20; handläggarens ursprungliga motivering.



\### Felflöden



\- En handläggare eller servicerådgivare

&#x20; försöker godkänna beloppet.

\- Teamledaren försöker ändra

&#x20; handläggarens ursprungliga motivering.

\- Ärendet väntar inte på godkännande.



\### Eftervillkor



Teamledarens beslut är registrerat

och ärendets historik är bevarad.



\---



\## UC-07 – Följa ärende och historik



\### Aktörer



Servicerådgivare, handläggare och teamledare.



\### Förvillkor



\- Användaren är inloggad.

\- Användaren har behörighet att se ärendet.



\### Huvudflöde



1\. Användaren öppnar ärendelistan.

2\. Användaren väljer ett ärende.

3\. Systemet kontrollerar användarens behörighet.

4\. Systemet visar ärendets aktuella status.

5\. Systemet visar tillgänglig ärendehistorik.

6\. Användaren kan läsa beslut och motivering

&#x20;  när ärendet har beslutats.



\### Alternativa flöden



\- Användaren söker och filtrerar ärenden.

\- Servicerådgivaren lämnar en kommentar

&#x20; om ett fattat beslut.

\- Handläggaren skriver en intern anteckning.

\- Handläggaren öppnar ett beslutat ärende

&#x20; igen om ny information tillkommer.

\- Användaren får information om uppdateringar

&#x20; genom applikationens notislista.



\### Felflöden



\- Verkstaden försöker öppna en annan

&#x20; verkstads ärende.

\- Verkstaden försöker läsa interna anteckningar.

\- Användaren försöker ta bort ett ärende

&#x20; som redan har skickats in.



\### Eftervillkor



Användaren har fått tillgång till den information

som användarens roll tillåter.



Ändringar registreras i ärendets historik.



\---



\## UC-08 – Visa statistik



\### Aktör



Teamledare.



\### Förvillkor



\- Användaren är inloggad som teamledare.



\### Huvudflöde



1\. Teamledaren öppnar statistikvyn.

2\. Systemet hämtar relevant ärendedata.

3\. Systemet beräknar beslutstiden från

&#x20;  inskickning till beslut.

4\. Tid som ärendet väntat på komplettering

&#x20;  från verkstaden exkluderas.

5\. Systemet visar statistik över beslutstid.

6\. Systemet visar uppföljning mot målet

&#x20;  på två arbetsdagar.



\### Alternativa flöden



\- Teamledaren visar antal ärenden per verkstad.

\- Teamledaren granskar återkommande fel

&#x20; per bilmodell.

\- Teamledaren visar beslutstid per handläggare.



\### Felflöden



\- Det finns inga beslutade ärenden.

&#x20; Systemet visar ett tomt tillstånd.

\- En servicerådgivare försöker läsa statistik.

\- En handläggare försöker läsa andra

&#x20; handläggares beslutstider.



\### Eftervillkor



Teamledaren kan följa upp verksamhetens

beslutstider och identifiera förbättringsområden.



\---



\## Källa



Learnpoint – Case: Polestar.

Kundfrågor och svar.



