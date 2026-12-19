# 09 – Napnyitási folyamat vezérlése

## Cél

Kapcsold össze a kérdés-, kategória- és összegbeviteli lépéseket egy megszakítható, ismételhető napnyitási folyamattá.

## Feladat

- A „REGISZTRÁL VÁLTÓT?” kérdés Nem válasza hagyja ki a váltóbevitelt, és indítsa el a napnyitás véglegesítési útját.
- Igen válasznál következzen pénznemválasztás, összegbevitel és jóváhagyás, majd „REGISZTRÁL MÉG VÁLTÓT?” kérdés.
- A második kérdés Igen válasza korlátlanul térjen vissza a pénznemválasztáshoz; Nem válasza fejezze be a váltóregisztrálást, és indítsa el a napnyitás véglegesítési útját.
- Mindkét Nem ág ugyanarra a véglegesítési útvonalra jusson; az első Nem ágban ne jöjjön létre váltóbejegyzés.
- A jóváhagyott ideiglenes bejegyzéseket a folyamat végéig őrizd meg.
- A TÖRLÉS bármely napnyitási lépésben dobja el a teljes folyamatot és a jóváhagyott ideiglenes bejegyzéseket; térjen vissza a Zárt menübe.

## Elfogadási feltételek

- A kezdeti Nem váltóbejegyzés nélkül, a rögzítés utáni Nem a meglévő bejegyzésekkel, valamint az egy vagy több váltó rögzítése és ismételhető Igen ciklusa helyes útvonalon halad.
- A megszakítás után nincs aktív nap vagy történeti rekord, és a Zárt menü jelenik meg.
- A teljes folyamat Core-állapotgép tesztekkel fedett, beleértve mindkét Nem ágat, az ismételhető ciklust, a navigációt és jóváhagyást.

## Függőségek

- `04-zart-menu-es-napnyitas-inditasa.md`
- `05-megerosito-dialogus.md`
- `06-valtopenz-kategoria-valasztas.md`
- `07-pontos-osszegbevitel.md`
- `08-osszegkorlat-es-wpf-hibauzenet.md`

## Források

- `requirements/napnyitas-requirements.md`: NAP-FR-004–006, NAP-FR-010–012; „Folyamat áttekintése”.
