# 13 – Naprekord lezárása és történeti visszakeresése

## Cél

Biztosítsd, hogy egy későbbi napzárás a meglévő aktív naprekordot zárja le, és a rekord a történetben megmaradjon.

## Feladat

- Adj a Core memóriabeli/domain nyilvántartásához olyan műveletet, amely az aktív napot `Closed` állapotba teszi, lezárási időponttal, majd törli az aktív nap hivatkozását.
- A lezárás ne hozzon létre új napnyitási rekordot, és ne módosítsa a nyitáskori pénztáros-, üzemmód-, váltó- vagy bizonylatadatokat.
- Tedd lehetővé a naprekordok dátum szerinti történeti visszakeresését az aktuális process életciklusa alatt.
- Ez a feladat nem valósítja meg a napzárás teljes felhasználói folyamatát vagy annak bizonylatát.

## Elfogadási feltételek

- Lezárás után a rekord `Closed`, a lezárási időpont kitöltött, aktív nap nincs.
- A rekord és a bizonylat az aktuális process memóriabeli nyilvántartásából dátum szerint visszakereshető marad; újraindítás utáni megőrzés nem elvárás.
- A történeti adatváltozatlanságot és az ismételt/érvénytelen lezárási kísérleteket célzott teszt fedi.

## Függőségek

- `03-naprekord-tarolas-es-invariansok.md`
- `12-sikeres-velegesites-es-normal-allapot.md`

## Források

- `requirements/napnyitas-requirements.md`: „Sikeresen megnyitott nap adatai”, „Folyamaton belüli pénztárgép-nyilvántartás és invariánsok”.
