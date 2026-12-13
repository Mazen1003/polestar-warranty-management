# User Stories

## EP-01 – Inloggning och behörighet

### US-1.1 – Inloggning

**Roll:** Alla roller  
**Prioritet:** Must  
**Size:** M  
**Use case:** [UC-01](03-use-cases.md#uc-01--logga-in)

Som användare vill jag kunna logga in så att jag får
tillgång till systemet.

#### Acceptanskriterier

- [ ] Givet att användaren har ett giltigt konto,
  när rätt inloggningsuppgifter anges,
  så loggas användaren in.
- [ ] Givet att inloggningsuppgifterna är felaktiga,
  när användaren försöker logga in,
  så nekas inloggningen.

### US-1.2 – Behörighet

**Roll:** Alla roller  
**Prioritet:** Must  
**Size:** M  
**Use case:** [UC-07](03-use-cases.md#uc-07--följa-ärende-och-historik)

Som användare vill jag ha tillgång till information
och funktioner som tillhör min roll.

#### Acceptanskriterier

- [ ] Givet att användaren tillhör en verkstad,
  när ärendelistan öppnas,
  så visas endast den egna verkstadens ärenden.
- [ ] Givet att användaren är teamledare,
  när ärendelistan öppnas,
  så visas samtliga ärenden.
- [ ] Givet att användaren saknar behörighet,
  när en skyddad funktion används,
  så nekas åtkomst.
- [ ] Givet att användaren är servicerådgivare,
  när ett ärende öppnas,
  så visas inte handläggarnas interna anteckningar.

---

## EP-02 – Ärendehantering

### US-2.1 – Skapa utkast

**Roll:** Servicerådgivare  
**Prioritet:** Must  
**Size:** M  
**Use case:** [UC-02](03-use-cases.md#uc-02--skapa-och-skicka-in-ärende)

Som servicerådgivare vill jag kunna spara ett ärende
som utkast så att jag kan komplettera informationen
senare.

#### Acceptanskriterier

- [ ] Givet att servicerådgivaren skapar ett ärende,
  när ärendet sparas som utkast,
  så får ärendet status Utkast.
- [ ] Givet att ärendet är ett utkast,
  när servicerådgivaren redigerar det,
  så sparas ändringarna.

### US-2.2 – Skicka in ärende

**Roll:** Servicerådgivare  
**Prioritet:** Must  
**Size:** M  
**Use case:** [UC-02](03-use-cases.md#uc-02--skapa-och-skicka-in-ärende)

Som servicerådgivare vill jag kunna skicka in
garanti- och goodwillärenden till Polestar.

#### Acceptanskriterier

- [ ] Givet att chassinummer, mätarställning,
  felbeskrivning, uppskattad kostnad och ärendetyp
  är ifyllda, när ärendet skickas in,
  så får ärendet status Inskickat.
- [ ] Givet att obligatorisk information saknas,
  när ärendet skickas in,
  så nekas inskickningen.

### US-2.3 – Följa ärende och historik

**Roll:** Alla roller  
**Prioritet:** Must  
**Size:** M  
**Use case:** [UC-07](03-use-cases.md#uc-07--följa-ärende-och-historik)

Som användare vill jag kunna se ärendets status,
beslut och historik så att jag kan följa ärendet.

#### Acceptanskriterier

- [ ] Givet att användaren har behörighet till
  ärendet, när ärendet öppnas,
  så visas aktuell status och tillåten historik.
- [ ] Givet att ett slutgiltigt beslut har fattats,
  när ärendet öppnas,
  så visas beslutet och motiveringen.
- [ ] Givet att ett beslut ändras,
  när ändringen sparas,
  så registreras vem som gjorde ändringen och när.

### US-2.4 – Varning för dubbletter

**Roll:** Servicerådgivare  
**Prioritet:** Should  
**Size:** S  
**Use case:** [UC-02](03-use-cases.md#uc-02--skapa-och-skicka-in-ärende)

Som servicerådgivare vill jag få en varning om det
redan finns ett öppet ärende med samma chassinummer.

#### Acceptanskriterier

- [ ] Givet att ett öppet ärende med samma
  chassinummer finns, när ett nytt ärende skapas,
  så visas en varning utan att skyddad information
  från andra verkstäder avslöjas.
- [ ] Givet att en varning visas,
  när servicerådgivaren väljer att fortsätta,
  så kan ärendet fortfarande skapas.

### US-2.5 – Sökning och filtrering

**Roll:** Alla roller  
**Prioritet:** Should  
**Size:** M  
**Use case:** [UC-07](03-use-cases.md#uc-07--följa-ärende-och-historik)

Som användare vill jag kunna söka och filtrera
ärenden så att jag hittar rätt ärende.

#### Acceptanskriterier

- [ ] Givet att ärenden finns,
  när användaren söker på chassinummer,
  så visas matchande ärenden som användaren
  har behörighet till.
- [ ] Givet att användaren filtrerar på status,
  typ, verkstad eller datum,
  när filtret används,
  så visas matchande ärenden inom användarens
  behörighet.

### US-2.6 – Notiser

**Roll:** Alla roller  
**Prioritet:** Could  
**Size:** M  
**Use case:** [UC-07](03-use-cases.md#uc-07--följa-ärende-och-historik)

Som användare vill jag få notiser i systemet
så att jag får information om uppdateringar
och beslut.

#### Acceptanskriterier

- [ ] Givet att ett ärende uppdateras eller beslutas,
  när ändringen sparas,
  så visas en notis för berörda användare.
- [ ] Givet att användaren har fått notiser,
  när notislistan öppnas,
  så visas användarens egna notiser.

### US-2.7 – Kommentarer

**Roll:** Servicerådgivare och handläggare  
**Prioritet:** Should  
**Size:** M  
**Use case:** [UC-07](03-use-cases.md#uc-07--följa-ärende-och-historik)

Som användare vill jag kunna kommentera ett ärende
så att information kan utbytas mellan verkstaden
och handläggaren.

#### Acceptanskriterier

- [ ] Givet att användaren har behörighet till ärendet,
  när en kommentar skickas,
  så sparas kommentaren.
- [ ] Givet att handläggaren skriver en intern anteckning,
  när servicerådgivaren öppnar ärendet,
  så visas inte anteckningen.

### US-2.8 – Bifoga bilder

**Roll:** Servicerådgivare  
**Prioritet:** Could  
**Size:** M  
**Use case:** [UC-02](03-use-cases.md#uc-02--skapa-och-skicka-in-ärende)

Som servicerådgivare vill jag kunna bifoga bilder
för att dokumentera felet.

#### Acceptanskriterier

- [ ] Givet att ett ärende skapas,
  när en bild bifogas,
  så kopplas bilden till ärendet.
- [ ] Givet att inga bilder har bifogats,
  när all obligatorisk information är ifylld,
  så kan ärendet skickas in.

---

## EP-03 – Handläggning, beslut och statistik

### US-3.1 – Ärendekö

**Roll:** Handläggare  
**Prioritet:** Must  
**Size:** M  
**Use case:** [UC-03](03-use-cases.md#uc-03--hantera-ärendekö)

Som handläggare vill jag kunna ta ärenden från
en gemensam kö så att ärenden hanteras i rätt
ordning.

#### Acceptanskriterier

- [ ] Givet att flera inskickade ärenden finns,
  när ärendekön öppnas,
  så sorteras ärendena med äldst först inom
  respektive prioritetsgrupp.
- [ ] Givet att en bil står kvar på verkstaden,
  när ärendekön visas,
  så prioriteras det ärendet.

### US-3.2 – Komplettering

**Roll:** Handläggare och servicerådgivare  
**Prioritet:** Must  
**Size:** M  
**Use case:** [UC-04](03-use-cases.md#uc-04--begära-och-lämna-komplettering)

Som handläggare vill jag kunna begära mer
information från verkstaden så att jag kan
fatta ett beslut.

#### Acceptanskriterier

- [ ] Givet att information saknas,
  när handläggaren begär komplettering,
  så får ärendet status Behöver mer information.
- [ ] Givet att verkstaden har kompletterat ärendet,
  när ärendet skickas tillbaka,
  så blir det tillgängligt för handläggaren igen.
- [ ] Givet att ärendet väntar på verkstaden,
  när beslutstiden beräknas,
  så räknas inte väntetiden med.

### US-3.3 – Fatta beslut

**Roll:** Handläggare  
**Prioritet:** Must  
**Size:** L  
**Use case:** [UC-05](03-use-cases.md#uc-05--fatta-beslut)

Som handläggare vill jag kunna fatta ett beslut
med motivering så att verkstaden får ett besked.

#### Acceptanskriterier

- [ ] Givet att handläggaren granskar ärendet,
  när ärendetypen fastställs,
  så kan handläggaren välja garanti eller goodwill.
- [ ] Givet att ärendet är redo för beslut,
  när handläggaren fattar beslut,
  så kan Godkänt, Delvis godkänt eller Avslaget väljas.
- [ ] Givet att beslutet är Delvis godkänt,
  när beslutet registreras,
  så anges ett belopp.
- [ ] Givet att motivering saknas,
  när beslutet sparas,
  så nekas beslutet.
- [ ] Givet att handläggaren bedömer ett goodwillärende,
  när bilens uppgifter granskas,
  så kan bilens ålder beräknas utifrån datumet för
  första registrering och jämföras tillsammans med
  mätarställningen mot riktlinjen på under fem år
  och under 100 000 km.

### US-3.4 – Godkänna stora belopp

**Roll:** Teamledare  
**Prioritet:** Must  
**Size:** M  
**Use case:** [UC-06](03-use-cases.md#uc-06--godkänna-stora-belopp)

Som teamledare vill jag kunna godkänna eller
avslå stora belopp.

**Förtydligande:** Vilket belopp gränsen gäller och
hanteringen vid teamledarens avslag är föreslagna
tolkningar som behöver bekräftas av kunden.

#### Acceptanskriterier

- [ ] Givet att det föreslagna godkända beloppet
  överstiger 20 000 kr, när handläggaren registrerar
  beslutet, så får ärendet status Väntar på teamledare.
- [ ] Givet att det föreslagna godkända beloppet
  är exakt 20 000 kr, när beslutet registreras,
  så krävs inget godkännande från teamledaren.
- [ ] Givet att ett ärende väntar på teamledaren,
  när teamledaren godkänner eller avslår beloppet,
  så registreras beslutet.
- [ ] Givet att teamledaren godkänner beloppet,
  när godkännandet registreras,
  så får ärendet status Beslutat.
- [ ] Givet att teamledaren avslår det föreslagna
  beloppet, när avslaget registreras,
  så återgår ärendet till handläggaren med status
  Inskickat och tidigare beslut bevaras i historiken.
- [ ] Givet att handläggaren har skrivit en motivering,
  när teamledaren fattar sitt beslut,
  så förblir handläggarens motivering oförändrad.

### US-3.5 – Beslutstid och statistik

**Roll:** Handläggare och teamledare  
**Prioritet:** Must  
**Size:** M  
**Use case:** [UC-08](03-use-cases.md#uc-08--visa-statistik)

Som handläggare och teamledare vill jag kunna
se statistik enligt min behörighet så att jag
kan följa upp verksamheten.

**Förtydligande:** Handläggarens tillgång till
övergripande statistik är en föreslagen
behörighetsfördelning. Den exakta omfattningen
behöver bekräftas av kunden.

#### Acceptanskriterier

- [ ] Givet att ett ärende har beslutats,
  när beslutstiden beräknas,
  så mäts tiden från inskickning till slutgiltigt
  beslut, exklusive väntetid hos verkstaden.
- [ ] Givet att slutgiltigt beslutade ärenden finns,
  när statistikvyn öppnas av en behörig användare,
  så visas beslutstiderna i förhållande till målet
  på två arbetsdagar.
- [ ] Givet att slutgiltigt beslutade ärenden finns,
  när statistikvyn öppnas av en behörig användare,
  så visas andelen ärenden som beslutats inom
  två arbetsdagar.
- [ ] Givet att teamledaren öppnar statistiken,
  när beslutstid per handläggare efterfrågas,
  så visas informationen.
- [ ] Givet att slutgiltigt beslutade ärenden finns,
  när statistikvyn öppnas av en behörig användare,
  så visas andelen godkända ärenden.
- [ ] Givet att garanti- och goodwillärenden finns,
  när en behörig användare granskar statistiken,
  så kan statistiken visas per ärendetyp.
- [ ] Givet att ärenden finns från olika verkstäder,
  när en behörig användare granskar statistiken,
  så visas antal ärenden per verkstad.
- [ ] Givet att ärenden med samma fel och bilmodell
  finns, när en behörig användare granskar statistiken,
  så kan återkommande fel per bilmodell visas.
- [ ] Givet att användaren är handläggare,
  när statistikvyn öppnas,
  så visas endast tillåten övergripande statistik.
- [ ] Givet att inga slutgiltigt beslutade ärenden finns,
  när beslutstider eller andelar ska beräknas,
  så visas att underlag för beräkning saknas.

### US-3.6 – Återöppna ärende

**Roll:** Handläggare  
**Prioritet:** Should  
**Size:** M  
**Use case:** [UC-05](03-use-cases.md#uc-05--fatta-beslut)

Som handläggare vill jag kunna återöppna ett
beslutat ärende för att göra en ny bedömning.

#### Acceptanskriterier

- [ ] Givet att ett ärende är beslutat,
  när handläggaren återöppnar ärendet,
  så kan det handläggas igen.
- [ ] Givet att ett ärende återöppnas,
  när historiken visas,
  så finns tidigare beslut kvar.
- [ ] Givet att ärendet återöppnas,
  när ändringen sparas,
  så registreras vem som gjorde ändringen och när.

### US-3.7 – Omfördela ärende

**Roll:** Teamledare  
**Prioritet:** Should  
**Size:** S  
**Use case:** [UC-03](03-use-cases.md#uc-03--hantera-ärendekö)

Som teamledare vill jag kunna omfördela ärenden
mellan handläggare.

#### Acceptanskriterier

- [ ] Givet att ett ärende har en handläggare,
  när teamledaren väljer en annan handläggare,
  så uppdateras ärendets tilldelning.
- [ ] Givet att ärendet omfördelas,
  när ändringen sparas,
  så registreras ändringen i historiken.

### US-3.8 – Visa tidigare beslut

**Roll:** Handläggare  
**Prioritet:** Should  
**Size:** M  
**Use case:** [UC-05](03-use-cases.md#uc-05--fatta-beslut)

Som handläggare vill jag kunna se tidigare beslut
för samma bilmodell så att bedömningarna blir
enhetliga.

#### Acceptanskriterier

- [ ] Givet att tidigare beslut finns för samma bilmodell,
  när handläggaren granskar ärendet,
  så kan tidigare beslut visas.
- [ ] Givet att inga tidigare beslut finns för bilmodellen,
  när handläggaren söker efter beslut,
  så visas inga matchande beslut.

---

## Missbruksberättelser

### MB-1 – Obehörig åtkomst till ärenden

**Epic:** EP-01  
**Prioritet:** Must  
**Size:** M  
**Label:** security  
**Use case:** [UC-07](03-use-cases.md#uc-07--följa-ärende-och-historik)

Som obehörig användare försöker jag komma åt
en annan verkstads ärenden.

#### Acceptanskriterier

- [ ] Givet att användaren tillhör verkstad A,
  när användaren försöker läsa ett ärende från
  verkstad B, så nekas åtkomst.
- [ ] Givet att användaren tillhör verkstad A,
  när användaren försöker ändra ett ärende från
  verkstad B, så nekas åtgärden.

### MB-2 – Ändra beslut och historik

**Epic:** EP-03  
**Prioritet:** Must  
**Size:** M  
**Label:** security  
**Use case:** [UC-05](03-use-cases.md#uc-05--fatta-beslut)

Som obehörig användare försöker jag ändra ett
beslut utan att ändringen syns i historiken.

#### Acceptanskriterier

- [ ] Givet att ett beslut har fattats,
  när någon försöker ändra beslutet utan att
  ändringen registreras,
  så nekas ändringen.
- [ ] Givet att ett ärende har skickats in,
  när någon försöker ta bort ärendet,
  så nekas borttagningen.

### MB-3 – Obehörig åtkomst till statistik

**Epic:** EP-01  
**Prioritet:** Must  
**Size:** S  
**Label:** security  
**Use case:** [UC-08](03-use-cases.md#uc-08--visa-statistik)

Som obehörig användare försöker jag komma åt
statistik som jag saknar behörighet till.

#### Acceptanskriterier

- [ ] Givet att användaren är servicerådgivare,
  när användaren försöker hämta statistik,
  så nekas åtkomst.
- [ ] Givet att användaren är handläggare,
  när användaren försöker hämta statistik
  över andra handläggare,
  så nekas åtkomst.
- [ ] Givet att användaren inte är teamledare,
  när beslutstid per handläggare efterfrågas,
  så nekas åtkomst.