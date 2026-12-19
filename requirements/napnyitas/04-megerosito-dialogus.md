# 05 – Megerősítő dialógus

## Cél

Készíts újrahasználható Core-beli igen/nem dialógusmodellt a napnyitási váltópénz-kérdésekhez.

## Feladat

- A dialógus jelenítse meg a kérdés szövegét, az Igen/Nem válaszokat és a kijelölést.
- Legyen példányonként konfigurálható az alapértelmezett válasz; a napnyitás két kérdésénél az Igen az alapértelmezés.
- A szimulátor fel/le gombjai változtassák a kijelölést, a Készpénz összesen gomb hagyja jóvá.
- A dialógusmodellt a Core-ban tartsd; a WPF csak a kijelzőmodell alapján rajzoljon.
- A 4 soros kijelző első 3 sora tartalmazhatja a prompt üzenetet, az utolsó sor két félre osztva tartalmazza az Igen/Nem gombokat.

## Elfogadási feltételek

- Mindkét válasz elérhető és jóváhagyható.
- Az alapértelmezés példányonként megadható, és az Igen/Nem sorrend, valamint a kezdőkijelölés tesztelt.
- A dialógus állapotváltozásai determinisztikus xUnit tesztekkel fedettek.

## Függőségek

- `01-napnyitas-domainmodell.md`
- `04-zart-menu-es-napnyitas-inditasa.md`

## Források

- `requirements/napnyitas-requirements.md`: NAP-FR-004, NAP-FR-006, NAP-FR-012; „Dialógustípusok”.
