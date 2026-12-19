# 03 – Naprekord-tárolás és invariánsok

## Cél

Valósítsd meg a 01–02. feladatban meghatározott memóriabeli, folyamat-élettartamú napnyilvántartást úgy, hogy a nyitott nap invariánsa és a történeti adatok megőrzése minden műveletnél érvényesüljön.

## Feladat

- Készíts Core-ból használható memóriabeli nyilvántartást az aktív nap lekérdezésére, a naprekordok folyamaton belüli visszakeresésére és a napnyitás végleges rögzítésére.
- A rekord, a váltóbejegyzések és a bizonylat-pillanatkép egyetlen logikai műveletben kerüljön rögzítésre.
- A kezdéskor és véglegesítéskor is ellenőrizd, hogy nincs már nyitott nap; párhuzamos vagy ismételt véglegesítés ne hozhasson létre két `Open` rekordot.
- A történeti nyitáskori adatok legyenek változatlanok, az aktív nap pedig azonosítóval legyen hivatkozható.

## Elfogadási feltételek

- A naprekordok és az aktív nap az aktuális processen belül visszaolvashatók; egy új process nyilvántartása üres.
- Legfeljebb egy `Open` nap létezik; a párhuzamos véglegesítési kísérletből legfeljebb egy sikerül.
- Sikertelen vagy megszakított folyamat nem hagy félkész rekordot a történetben.
- Célzott tesztek fedik a visszaolvasást, az atomikus véglegesítést és az egy-nyitott-nap invariánst.

## Függőségek

- `01-napnyitas-domainmodell.md`
- `02-tarolasi-es-idoalap-dontes.md`

## Források

- `requirements/napnyitas-requirements.md`: „Folyamaton belüli pénztárgép-nyilvántartás és invariánsok”.
