# 14 – Integrált elfogadási tesztek

## Cél

Igazold a napnyitás teljes felhasználói útját a zárt menütől a normál állapotig, valamint a történeti adatok követelményeit.

## Feladat

- Adj integrált teszteket mindkét váltóregisztrálási Nem ágra: kezdeti kihagyásra üres bejegyzéslistával, valamint az ismétlődő kérdés Nem válaszára a korábban jóváhagyott bejegyzések megőrzésével. Fedje le a HUF/EUR rögzítést, ismételt bejegyzéseket, megszakítást és sikeres véglegesítést is.
- Ellenőrizd a nyugta pozitív összegekre vonatkozó feltételes sorait, formázását, 32 karakteres tördelését és megőrzését.
- Ellenőrizd a 10 000 000-es összeghatár elfogadási/elutasítási eseteit, valamint az előírt WPF-hibaüzenet UI-kapcsolatát.
- Ellenőrizd, hogy csak egy nyitott nap lehet, a rekordok a process életciklusa alatt visszakereshetők, egy új process pedig üres nyilvántartással indul; napzárás után a rekord `Closed` állapotban marad.
- Futtasd a projekt `AGENTS.md`-ben megadott build- és teljes tesztparancsait.

## Elfogadási feltételek

- Az integrált forgatókönyvek a követelménydokumentum elfogadási tesztjeit lefedik.
- A tesztek determinisztikusak; időforrást és tárolást a 02. feladatban rögzített megoldás szerint kezelik.
- `dotnet build FisCatNeonSimulator.slnx` és `dotnet test FisCatNeonSimulator.slnx` sikeres.

## Függőségek

- `04-zart-menu-es-napnyitas-inditasa.md`–`13-napzarasi-eletciklus-es-tortenet.md`

## Források

- `requirements/napnyitas-requirements.md`: „Elfogadási tesztek”.
- `AGENTS.md`: „Ellenőrzés”.
