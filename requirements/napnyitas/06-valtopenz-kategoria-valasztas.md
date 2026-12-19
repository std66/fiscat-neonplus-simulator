# 06 – Váltópénz-kategória kiválasztása

## Cél

Most már implementálva van az, hogy a szimulátor zárt állapotából a felhasználó el tudja indítani a Napnyitás folyamatát, amelynek hatására a pénztárgép megjeleníti a "Regisztrál váltót? Igen/Nem" kérdést.
Ha a felhasználó az Igen-t választja: Használd a meglévő menüdialógust a napnyitási váltópénz HUF/EUR kategóriájának kiválasztására.

## Feladat

- Hozz létre pontosan két elemből álló HUF/EUR listát HUF alapértelmezett kijelöléssel.
- A fel/le navigáció és a kék Készpénz összesen gomb viselkedése egyezzen a meglévő menümintával.
- A választott pénznem kerüljön át a következő összegbeviteli lépésbe.

## Elfogadási feltételek

- A Napnyitási folyamat véglegesítéséig a Napnyitást minden lépésben meg lehet szakítani a Törlés gombbal.
- A lista csak HUF és EUR elemeket tartalmaz, első megjelenésekor HUF kijelölt.
- Mindkét kategória navigálható és kiválasztható; a választott pénznem nem cserélődik fel a következő lépésben.
- A kategórialista és a léptetés Core-tesztelt.

## Függőségek

- `05-zart-menu-es-napnyitas-inditasa.md`

## Források

- `requirements/napnyitas-requirements.md`: NAP-FR-005; „Dialógustípusok”.
- `utmutato/Neon_Kezelesi_utasitas_page-0049.jpg`
