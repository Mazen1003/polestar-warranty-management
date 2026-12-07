\# 04 – User Stories



\## Syfte



Dokumentet beskriver systemets funktionella krav

utifrån kundens svar den 7 december 2026.



Varje user story innehåller ett ID, en användarroll,

en prioritering, ett relaterat use case och

acceptanskriterier enligt Givet/När/Så.



\## MoSCoW



\- Must: Måste implementeras i första versionen.

\- Should: Bör implementeras om tiden räcker.

\- Could: Önskvärd funktion med lägre prioritet.

\- Won't: Ingår inte i första versionen.



\---



\# EP-01 – Authentication \& Security



\## US-1.1 – Logga in



\*\*Roll:\*\* Alla roller  

\*\*Prioritet:\*\* Must  

\*\*Size:\*\* M  

\*\*Use case:\*\* UC-01



Som användare vill jag kunna logga in så att

jag får tillgång till systemet.



\### Acceptanskriterier



\- \[ ] Givet att jag har ett giltigt konto,

&#x20; när jag anger rätt inloggningsuppgifter,

&#x20; så loggas jag in.



\- \[ ] Givet att jag anger felaktiga uppgifter,

&#x20; när jag försöker logga in,

&#x20; så nekas inloggningen.



\---



\## US-1.2 – Rollbaserad behörighet



\*\*Roll:\*\* Alla roller  

\*\*Prioritet:\*\* Must  

\*\*Size:\*\* M  

\*\*Use case:\*\* UC-01, UC-07



Som användare vill jag endast ha tillgång till

funktioner och information som min roll tillåter,

så att obehörig åtkomst förhindras.



\### Acceptanskriterier



\- \[ ] Givet att jag är inloggad,

&#x20; när jag öppnar systemet,

&#x20; så visas funktioner enligt min roll.



\- \[ ] Givet att jag tillhör en verkstad,

&#x20; när jag hämtar ärenden,

&#x20; så visas endast den egna verkstadens ärenden.



\- \[ ] Givet att jag saknar behörighet,

&#x20; när jag anropar en skyddad endpoint,

&#x20; så nekas åtkomst.



\- \[ ] Givet att jag är servicerådgivare,

&#x20; när jag hämtar ett ärendes information,

&#x20; så visas inga interna anteckningar.



\---



\# EP-02 – Case Management



\## US-2.1 – Skapa och spara utkast



\*\*Roll:\*\* Servicerådgivare  

\*\*Prioritet:\*\* Must  

\*\*Size:\*\* M  

\*\*Use case:\*\* UC-02



Som servicerådgivare vill jag kunna skapa och

spara ett ärende som utkast så att jag kan

samla information innan det skickas in.



\### Acceptanskriterier



\- \[ ] Givet att jag är inloggad som servicerådgivare,

&#x20; när jag skapar ett utkast,

&#x20; så sparas ärendet med status Utkast.



\- \[ ] Givet att obligatorisk information saknas,

&#x20; när jag sparar ett utkast,

&#x20; så kan utkastet fortfarande sparas.



\- \[ ] Givet att ett ärende är ett utkast,

&#x20; när jag redigerar det,

&#x20; så sparas ändringarna.



\- \[ ] Givet att jag skapar ett ärende,

&#x20; när det sparas,

&#x20; så kopplas det till min verkstad.



\---



\## US-2.2 – Skicka in ärende



\*\*Roll:\*\* Servicerådgivare  

\*\*Prioritet:\*\* Must  

\*\*Size:\*\* M  

\*\*Use case:\*\* UC-02



Som servicerådgivare vill jag kunna skicka in

ett garanti- eller goodwillärende så att

Polestar kan granska det.



\### Acceptanskriterier



\- \[ ] Givet att chassinummer, mätarställning,

&#x20; felbeskrivning, uppskattad kostnad och typ

&#x20; är giltiga,

&#x20; när jag skickar in ärendet,

&#x20; så får ärendet status Inskickat.



\- \[ ] Givet att obligatorisk information saknas,

&#x20; när jag försöker skicka in ärendet,

&#x20; så nekas inskickningen.



\- \[ ] Givet att ett ärende skickas in,

&#x20; när det sparas,

&#x20; så registreras användare och tidpunkt.



\- \[ ] Givet att bilen står kvar på verkstaden,

&#x20; när jag markerar detta vid inskickningen,

&#x20; så registreras ärendet som prioriterat.



\---



\## US-2.3 – Följa ärenden och historik



\*\*Roll:\*\* Alla roller  

\*\*Prioritet:\*\* Must  

\*\*Size:\*\* M  

\*\*Use case:\*\* UC-07



Som användare vill jag kunna se ärendets status,

beslut och historik så att jag vet vad som

har hänt och hur långt ärendet har kommit.



\### Acceptanskriterier



\- \[ ] Givet att jag tillhör en verkstad,

&#x20; när jag öppnar ärendelistan,

&#x20; så visas den egna verkstadens ärenden.



\- \[ ] Givet att ett ärende har uppdaterats,

&#x20; när jag öppnar ärendet,

&#x20; så visas aktuell status.



\- \[ ] Givet att ett ärende har beslutats,

&#x20; när jag öppnar ärendet,

&#x20; så visas beslutet och motiveringen.



\- \[ ] Givet att ärendets status eller beslut ändras,

&#x20; när ändringen sparas,

&#x20; så registreras händelsen, användaren och tidpunkten.



\---



\## US-2.4 – Varning för dubbletter



\*\*Roll:\*\* Servicerådgivare  

\*\*Prioritet:\*\* Should  

\*\*Size:\*\* S  

\*\*Use case:\*\* UC-02



Som servicerådgivare vill jag få en varning

om ett öppet ärende med samma chassinummer

redan finns så att onödiga dubbletter undviks.



\### Acceptanskriterier



\- \[ ] Givet att ett öppet ärende med samma

&#x20; chassinummer finns inom mitt behörighetsområde,

&#x20; när jag skapar ett nytt ärende,

&#x20; så visas en varning.



\- \[ ] Givet att en varning visas,

&#x20; när jag väljer att fortsätta,

&#x20; så kan ärendet ändå skapas.



\- \[ ] Givet att ett annat ärende tillhör en

&#x20; annan verkstad,

&#x20; när dubblettkontrollen utförs,

&#x20; så avslöjas ingen information om det ärendet.



\---



\## US-2.5 – Söka och filtrera ärenden



\*\*Roll:\*\* Alla roller  

\*\*Prioritet:\*\* Should  

\*\*Size:\*\* M  

\*\*Use case:\*\* UC-03, UC-07



Som användare vill jag kunna söka och filtrera

ärenden så att jag snabbt hittar rätt information.



\### Acceptanskriterier



\- \[ ] Givet att jag har tillgång till ärenden,

&#x20; när jag söker på chassinummer,

&#x20; så visas matchande ärenden.



\- \[ ] Givet att jag väljer status, typ eller datum,

&#x20; när filtret tillämpas,

&#x20; så visas matchande ärenden.



\- \[ ] Givet att jag har behörighet att se

&#x20; flera verkstäders ärenden,

&#x20; när jag filtrerar på verkstad,

&#x20; så visas matchande ärenden.



\- \[ ] Givet att jag saknar åtkomst till ett ärende,

&#x20; när jag söker eller filtrerar,

&#x20; så visas inte ärendet.



\---



\## US-2.6 – Kommentera ärende



\*\*Roll:\*\* Servicerådgivare, Handläggare  

\*\*Prioritet:\*\* Should  

\*\*Size:\*\* M  

\*\*Use case:\*\* UC-07



Som användare vill jag kunna skriva kommentarer

i ett ärende så att kommunikationen samlas

på ett ställe.



\### Acceptanskriterier



\- \[ ] Givet att jag har behörighet till ärendet,

&#x20; när jag skriver en kommentar,

&#x20; så sparas kommentaren.



\- \[ ] Givet att en kommentar sparas,

&#x20; när ärendet öppnas,

&#x20; så visas avsändare och tidpunkt.



\- \[ ] Givet att ett ärende har beslutats,

&#x20; när verkstaden kommenterar beslutet,

&#x20; så sparas kommentaren utan att beslutet ändras.



\---



\## US-2.7 – Notiser



\*\*Roll:\*\* Alla roller  

\*\*Prioritet:\*\* Could  

\*\*Size:\*\* M  

\*\*Use case:\*\* UC-07



Som användare vill jag få notiser i systemet

så att jag uppmärksammas på viktiga förändringar.



\### Acceptanskriterier



\- \[ ] Givet att ett ärende behöver kompletteras,

&#x20; när statusen ändras,

&#x20; så får den berörda verkstaden en notis.



\- \[ ] Givet att ett ärende har beslutats,

&#x20; när beslutet registreras,

&#x20; så får den berörda verkstaden en notis.



\- \[ ] Givet att jag har fått en notis,

&#x20; när jag öppnar notislistan,

&#x20; så visas notisen.



\- \[ ] Givet att en notis tillhör en annan användare,

&#x20; när jag öppnar min notislista,

&#x20; så visas inte den notisen.



\---



\# EP-03 – Case Processing \& Decisions



\## US-3.1 – Hantera gemensam ärendekö



\*\*Roll:\*\* Handläggare  

\*\*Prioritet:\*\* Must  

\*\*Size:\*\* M  

\*\*Use case:\*\* UC-03



Som handläggare vill jag kunna ta ärenden från

en prioriterad kö så att rätt ärenden

hanteras först.



\### Acceptanskriterier



\- \[ ] Givet att inskickade ärenden finns,

&#x20; när jag öppnar kön,

&#x20; så visas tillgängliga ärenden.



\- \[ ] Givet att flera ärenden väntar,

&#x20; när kön visas,

&#x20; så prioriteras bilar som står kvar på verkstaden.



\- \[ ] Givet att ärenden har samma prioritet,

&#x20; när kön visas,

&#x20; så sorteras de med äldst först.



\- \[ ] Givet att jag väljer ett tillgängligt ärende,

&#x20; när tilldelningen sparas,

&#x20; så blir jag ansvarig handläggare.



\- \[ ] Givet att ett ärende redan har tagits,

&#x20; när en annan handläggare försöker ta det,

&#x20; så nekas den nya tilldelningen.



\---



\## US-3.2 – Begära och lämna komplettering



\*\*Roll:\*\* Handläggare, Servicerådgivare  

\*\*Prioritet:\*\* Must  

\*\*Size:\*\* L  

\*\*Use case:\*\* UC-04



Som handläggare vill jag kunna begära mer

information från verkstaden så att jag kan

fatta ett korrekt beslut.



\### Acceptanskriterier



\- \[ ] Givet att information saknas,

&#x20; när handläggaren begär komplettering,

&#x20; så får ärendet status Behöver mer information.



\- \[ ] Givet att komplettering begärs,

&#x20; när statusen ändras,

&#x20; så registreras väntetidens start.



\- \[ ] Givet att verkstaden kompletterar ärendet,

&#x20; när det skickas tillbaka,

&#x20; så får det status Inskickat.



\- \[ ] Givet att kompletteringen skickas tillbaka,

&#x20; när ändringen sparas,

&#x20; så registreras väntetidens slut.



\- \[ ] Givet att beslutstiden beräknas,

&#x20; när ärendet har väntat på verkstaden,

&#x20; så exkluderas väntetiden.



\---



\## US-3.3 – Fatta beslut



\*\*Roll:\*\* Handläggare  

\*\*Prioritet:\*\* Must  

\*\*Size:\*\* L  

\*\*Use case:\*\* UC-05



Som handläggare vill jag kunna fatta ett

motiverat beslut så att verkstaden får ett

tydligt besked.



\### Acceptanskriterier



\- \[ ] Givet att jag ansvarar för ett ärende,

&#x20; när jag granskar det,

&#x20; så kan jag fastställa garanti eller goodwill.



\- \[ ] Givet att ärendet är redo för beslut,

&#x20; när jag fattar ett beslut,

&#x20; så kan jag välja Godkänt, Delvis godkänt

&#x20; eller Avslaget.



\- \[ ] Givet att jag väljer Delvis godkänt,

&#x20; när beslutet sparas,

&#x20; så krävs ett giltigt delbelopp.



\- \[ ] Givet att motivering saknas,

&#x20; när jag försöker spara beslutet,

&#x20; så nekas det.



\- \[ ] Givet att beslutet inte kräver

&#x20; teamledarens godkännande,

&#x20; när det sparas,

&#x20; så får ärendet status Beslutat.



\- \[ ] Givet att ett beslut registreras,

&#x20; när det sparas,

&#x20; så registreras beslutsfattare och tidpunkt.



\---



\## US-3.4 – Godkänna stora belopp



\*\*Roll:\*\* Teamledare  

\*\*Prioritet:\*\* Must  

\*\*Size:\*\* L  

\*\*Use case:\*\* UC-06



Som teamledare vill jag kunna godkänna

eller avslå stora belopp så att ekonomiska

beslut kontrolleras.



\### Acceptanskriterier



\- \[ ] Givet att ett föreslaget godkänt belopp

&#x20; överstiger 20 000 kr,

&#x20; när handläggaren sparar beslutet,

&#x20; så får ärendet status Väntar på teamledare.



\- \[ ] Givet att beloppet är exakt 20 000 kr,

&#x20; när beslutet sparas,

&#x20; så krävs inget extra godkännande enligt

&#x20; beloppsgränsen.



\- \[ ] Givet att ett ärende väntar på teamledare,

&#x20; när teamledaren godkänner beloppet,

&#x20; så får ärendet status Beslutat.



\- \[ ] Givet att teamledaren avslår beloppet,

&#x20; när avslaget sparas,

&#x20; så registreras det separat i historiken.



\- \[ ] Givet att handläggarens motivering finns,

&#x20; när teamledaren fattar sitt beslut,

&#x20; så förblir motiveringen oförändrad.



\- \[ ] Givet att en handläggare försöker kringgå

&#x20; godkännandet,

&#x20; när ett slutgiltigt beslut skickas,

&#x20; så nekas åtgärden.



\---



\## US-3.5 – Interna anteckningar



\*\*Roll:\*\* Handläggare  

\*\*Prioritet:\*\* Should  

\*\*Size:\*\* S  

\*\*Use case:\*\* UC-07



Som handläggare vill jag kunna skriva interna

anteckningar så att intern information inte

behöver delas med verkstaden.



\### Acceptanskriterier



\- \[ ] Givet att jag har behörighet,

&#x20; när jag skriver en intern anteckning,

&#x20; så sparas den med användare och tidpunkt.



\- \[ ] Givet att en verkstad öppnar ärendet,

&#x20; när ärendeinformationen hämtas,

&#x20; så visas inte interna anteckningar.



\---



\## US-3.6 – Omfördela ärenden



\*\*Roll:\*\* Teamledare  

\*\*Prioritet:\*\* Should  

\*\*Size:\*\* S  

\*\*Use case:\*\* UC-03



Som teamledare vill jag kunna flytta ett

pågående ärende till en annan handläggare

så att arbetet kan fortsätta vid frånvaro.



\### Acceptanskriterier



\- \[ ] Givet att ett pågående ärende har en handläggare,

&#x20; när teamledaren väljer en annan handläggare,

&#x20; så uppdateras tilldelningen.



\- \[ ] Givet att tilldelningen ändras,

&#x20; när ändringen sparas,

&#x20; så registreras den i historiken.



\- \[ ] Givet att en servicerådgivare eller

&#x20; handläggare försöker omfördela ärendet,

&#x20; när åtgärden utförs,

&#x20; så nekas den.



\---



\## US-3.7 – Öppna beslutat ärende igen



\*\*Roll:\*\* Handläggare  

\*\*Prioritet:\*\* Should  

\*\*Size:\*\* M  

\*\*Use case:\*\* UC-07



Som handläggare vill jag kunna öppna ett

beslutat ärende igen när ny information

kommer fram.



\### Acceptanskriterier



\- \[ ] Givet att ett ärende har status Beslutat,

&#x20; när handläggaren öppnar ärendet igen,

&#x20; så återgår det till Inskickat.



\- \[ ] Givet att ett ärende öppnas igen,

&#x20; när ändringen sparas,

&#x20; så bevaras tidigare beslut.



\- \[ ] Givet att ärendet öppnas igen,

&#x20; när historiken visas,

&#x20; så framgår vem som öppnade ärendet och när.



\---



\## US-3.8 – Visa tidigare beslut



\*\*Roll:\*\* Handläggare  

\*\*Prioritet:\*\* Should  

\*\*Size:\*\* M  

\*\*Use case:\*\* UC-05



Som handläggare vill jag kunna läsa tidigare

beslut för samma bilmodell så att liknande

ärenden hanteras konsekvent.



\### Acceptanskriterier



\- \[ ] Givet att tidigare beslut finns för

&#x20; samma bilmodell,

&#x20; när jag söker efter modellen,

&#x20; så visas relevanta beslut.



\- \[ ] Givet att tidigare beslut visas,

&#x20; när jag öppnar ett resultat,

&#x20; så kan jag läsa beslutet och motiveringen.



\---



\# EP-04 – Statistics \& Reporting



\## US-4.1 – Visa beslutstid



\*\*Roll:\*\* Teamledare  

\*\*Prioritet:\*\* Must  

\*\*Size:\*\* L  

\*\*Use case:\*\* UC-08



Som teamledare vill jag kunna se beslutstider

så att jag kan följa upp målet om beslut

inom två arbetsdagar.



\### Acceptanskriterier



\- \[ ] Givet att ett ärende har beslutats,

&#x20; när beslutstiden beräknas,

&#x20; så används tiden mellan inskickning

&#x20; och slutgiltigt beslut.



\- \[ ] Givet att ärendet väntat på verkstaden,

&#x20; när beslutstiden beräknas,

&#x20; så exkluderas väntetiden.



\- \[ ] Givet att beslutade ärenden finns,

&#x20; när teamledaren öppnar statistikvyn,

&#x20; så visas beslutstider och andelen ärenden

&#x20; som klarat målet på två arbetsdagar.



\- \[ ] Givet att inga beslutade ärenden finns,

&#x20; när statistikvyn öppnas,

&#x20; så visas ett tomt tillstånd.



\---



\## US-4.2 – Statistik per handläggare



\*\*Roll:\*\* Teamledare  

\*\*Prioritet:\*\* Could  

\*\*Size:\*\* M  

\*\*Use case:\*\* UC-08



Som teamledare vill jag kunna se beslutstid

per handläggare så att jag kan identifiera

behov av stöd.



\### Acceptanskriterier



\- \[ ] Givet att beslutade ärenden finns,

&#x20; när teamledaren öppnar statistiken,

&#x20; så visas beslutstid per handläggare.



\- \[ ] Givet att en handläggare eller verkstad

&#x20; försöker hämta statistiken per handläggare,

&#x20; när endpointen anropas,

&#x20; så nekas åtkomst.



\---



\## US-4.3 – Statistik över ärendemönster



\*\*Roll:\*\* Teamledare  

\*\*Prioritet:\*\* Could  

\*\*Size:\*\* M  

\*\*Use case:\*\* UC-08



Som teamledare vill jag kunna se återkommande

fel och antal ärenden per verkstad så att

jag kan identifiera mönster.



\### Acceptanskriterier



\- \[ ] Givet att registrerade ärenden finns,

&#x20; när statistikvyn öppnas,

&#x20; så visas antal ärenden per verkstad.



\- \[ ] Givet att fel och bilmodell har registrerats

&#x20; på ett jämförbart sätt,

&#x20; när statistiken visas,

&#x20; så kan återkommande fel per modell identifieras.



\- \[ ] Givet att jag är servicerådgivare,

&#x20; när jag försöker hämta statistiken,

&#x20; så nekas åtkomst.



\---



\# Missbruksberättelser



\## MB-1 – Åtkomst till andra verkstäders ärenden



\*\*Prioritet:\*\* Must  

\*\*Size:\*\* M  

\*\*Use case:\*\* UC-07  

\*\*Epic:\*\* EP-01  

\*\*Label:\*\* security



Som obehörig användare försöker jag komma åt

en annan verkstads ärenden genom att ändra

ärendets ID i ett API-anrop.



\### Acceptanskriterier



\- \[ ] Givet att jag tillhör verkstad A,

&#x20; när jag försöker hämta ett ärende från

&#x20; verkstad B,

&#x20; så nekas åtkomst med 404.



\- \[ ] Givet att jag tillhör verkstad A,

&#x20; när jag försöker ändra ett ärende från

&#x20; verkstad B,

&#x20; så nekas åtgärden.



\- \[ ] Givet att jag söker efter ett annat

&#x20; verkstadsärende,

&#x20; när sökningen genomförs,

&#x20; så visas ingen skyddad information.



\---



\## MB-2 – Kringgå teamledarens godkännande



\*\*Prioritet:\*\* Must  

\*\*Size:\*\* M  

\*\*Use case:\*\* UC-05, UC-06  

\*\*Epic:\*\* EP-03  

\*\*Label:\*\* security



Som handläggare försöker jag kringgå

beloppsgränsen genom att själv godkänna

ett belopp över 20 000 kr.



\### Acceptanskriterier



\- \[ ] Givet att beloppet överstiger 20 000 kr,

&#x20; när handläggaren försöker slutföra beslutet,

&#x20; så förhindras ett slutgiltigt godkännande.



\- \[ ] Givet att en handläggare försöker anropa

&#x20; teamledarens godkännande-endpoint,

&#x20; när anropet genomförs,

&#x20; så returneras 403 Forbidden.



\- \[ ] Givet att ett ärende väntar på teamledaren,

&#x20; när en obehörig användare försöker ändra

&#x20; statusen till Beslutat,

&#x20; så nekas ändringen.



\---



\## MB-3 – Manipulera beslut och historik



\*\*Prioritet:\*\* Must  

\*\*Size:\*\* M  

\*\*Use case:\*\* UC-05, UC-07  

\*\*Epic:\*\* EP-01  

\*\*Label:\*\* security



Som obehörig användare försöker jag ändra

ett tidigare beslut eller ta bort historik

för att dölja en ändring.



\### Acceptanskriterier



\- \[ ] Givet att ett ärende har beslutats,

&#x20; när någon försöker skriva över det gamla

&#x20; beslutet direkt,

&#x20; så nekas ändringen.



\- \[ ] Givet att ett ärende har skickats in,

&#x20; när en användare försöker ta bort det,

&#x20; så nekas borttagningen.



\- \[ ] Givet att historik finns,

&#x20; när någon försöker radera den via API:et,

&#x20; så nekas åtgärden.



\- \[ ] Givet att en tillåten statusändring sker,

&#x20; när ändringen sparas,

&#x20; så registreras användare och tidpunkt.



\---



\## MB-4 – Obehörig åtkomst till statistik



\*\*Prioritet:\*\* Must  

\*\*Size:\*\* S  

\*\*Use case:\*\* UC-08  

\*\*Epic:\*\* EP-04  

\*\*Label:\*\* security



Som obehörig användare försöker jag läsa

statistik som endast teamledaren får se.



\### Acceptanskriterier



\- \[ ] Givet att jag är servicerådgivare,

&#x20; när jag anropar statistik-endpointen,

&#x20; så returneras 403 Forbidden.



\- \[ ] Givet att jag är handläggare,

&#x20; när jag försöker hämta beslutstid

&#x20; per handläggare,

&#x20; så returneras 403 Forbidden.



\---



\# Won't – Utanför första versionen



\- Riktiga betalningar.

\- Bilägarens inloggning.

\- E-postnotiser.

\- Realtidschatt.

\- Integration med Polestars riktiga system.

\- Administrationsgränssnitt för användarkonton.



\---



\## Källa



Learnpoint – Case: Polestar.

Kundfrågor och svar.



