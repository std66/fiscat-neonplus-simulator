# 01 – Napnyitás domainmodell

## Cél

Alakítsd ki a napnyitás és a megnyitott üzleti nap Core-beli, WPF-független modelljét a későbbi folyamat- és tárolási feladatok közös alapjaként.

## Feladat

- Vezesd be a folyamat lépéseit és a pénznemeket reprezentáló típusokat.
- Különítsd el a folyamatban lévő napnyitás ideiglenes adatait a sikeresen megnyitott nap történeti adataitól.
- Modellezd a jóváhagyott váltóbejegyzéseket külön tételekként; azonos pénznem többszöri rögzítésekor se vesszen el bejegyzés.
- A HUF összege legyen egész, az EUR legfeljebb két tizedesjegyű, pontos pénzreprezentációval; lebegőpontos típust ne használj.
- A sikeres nap rekordja tartalmazza legalább az egyedi azonosítót, dátumot/időpontot, állapotot, pénztárost, kezdő üzemmódot, váltóadatokat, regisztrálási tényt, bizonylat-pillanatképet és opcionális lezárási időpontot.

## Elfogadási feltételek

- Az összeg- és állapotmodellek Core-ban vannak, WPF-típusoktól függetlenül.
- A megszakított folyamat adatai nem értelmezhetők megnyitott napként.
- Az ismételt, azonos pénznemű bejegyzések veszteség nélkül megőrizhetők, és pénznemenként összesíthetők.
- Célzott xUnit tesztek fedik a pénzpontosságot, az állapotokat és az adatmodell alapvető invariánsait.

## Függőségek

- Nincs.

## Források

- `requirements/napnyitas-requirements.md`: „Nyilvántartandó állapot és adatok”, „Folyamaton belüli pénztárgép-nyilvántartás és invariánsok”.
- Projektirányelv: az üzleti logika a WPF-független Core-ban marad.
