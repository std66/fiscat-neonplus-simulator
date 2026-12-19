# 04 – Zárt menü és napnyitás indítása

## Cél

Kösd össze a meglévő bekapcsolás utáni menüt a napnyitás indításával, miközben a Napnyitás marad az alapértelmezett első menüpont.

## Feladat

- A kijelölt Napnyitás menüpont aktiválására indíts napnyitási folyamatot a Core állapotgépben.
- Gondoskodj róla, hogy napnyitás csak zárt állapotból legyen indítható akkor, ha a menüben a kijelölt menüpont a Napnyitás, és a felhasználó a Készpénz-Összesen gombot megnyomja.
- Már létező nyitott nap esetén ne indíts új, véglegesíthető napnyitást; a felhasználó kapjon a kijelzőmodellhez illő, egyértelmű visszajelzést. A UI-on ilyen állapot egyébként nem állhat elő, de a Core-nak illene vizsgálnia.
- Ne változtasd meg a többi menüpont működését, és ne jeleníts meg bérleti határidő-üzenetet.
- A napnyitás be nem fejezett folyamata során a Törlés gomb megszakítja a napnyitási folyamatot és zárt állapotba lépteti a szimulátort.

## Elfogadási feltételek

- Bekapcsolás után a Zárt menü jelenik meg, ahol a képernyőn a Napnyitás az első és kijelölt menüpont.
- A Napnyitás aktiválása a váltópénz-rögzítés kérdéséhez vezet.
- Nem zárt állapotból, illetve már nyitott nap mellett nem lehet új napot megnyitni.
- A menünavigáció meglévő viselkedését célzott állapotgép-tesztek továbbra is fedik.
- A be nem fejezett napnyitási folyamat visszavonható a Törlés gombbal.

## Függőségek

- `01-napnyitas-domainmodell.md`
- `03-naprekord-tarolas-es-invariansok.md`

## Források

- `requirements/napnyitas-requirements.md`: NAP-FR-001, NAP-FR-003, NAP-FR-015.
- `utmutato/Neon_Kezelesi_utasitas_page-0017.jpg`
- `utmutato/Neon_Kezelesi_utasitas_page-0018.jpg`
