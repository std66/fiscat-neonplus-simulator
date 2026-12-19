# 12 – Sikeres véglegesítés és normál állapot

## Cél

Véglegesítsd sikeresen a napnyitást egyetlen konzisztens műveletként, majd állítsd a pénztárgépet normál, értékesítésre kész állapotba.

## Feladat

- A „REGISZTRÁL VÁLTÓT?” kezdeti kérdés Nem válasza váltóbejegyzés nélkül indítsa a véglegesítést.
- A „REGISZTRÁL MÉG VÁLTÓT?” kérdés Nem válasza az addig jóváhagyott váltóbejegyzésekkel indítsa a véglegesítést.
- Mindkét Nem ág ugyanazt a véglegesítési folyamatot használja; a váltóregisztráció kihagyása ne eredményezzen nulla összegű készpénzsort a bizonylaton.
- A kezdeti kérdés Nem válaszának véglegesítése előtt a WPF jelenítsen meg natív Windows figyelmeztetést arról, hogy a pénztárgép engedi a nulla váltópénzzel történő napnyitást, de az a törvények szerint illegális.
- Rögzítsd együtt a naprekordot, a váltóbejegyzéseket, a bizonylat-pillanatképet és az aktív nap hivatkozását.
- A napnyitáskor rögzített pénztáros `TESZT`, a kezdő üzemmód pedig `FORINT` legyen.
- Sikeres véglegesítés után a normál állapot kijelzőjén jelenjen meg a pénztáros neve.
- Az EUR váltó rögzítése ne váltson automatikusan EURÓ üzemmódra; a külön manuális módváltás nincs e task hatókörében.

## Elfogadási feltételek

- Sikeres napnyitás egy `Open` napot és egy hozzá tartozó bizonylatot hoz létre.
- A kezdeti kérdés Nem válaszával létrejövő naprekord `Skipped` váltóregisztrálási ténnyel és üres bejegyzéslistával rendelkezik; a későbbi Nem ág megőrzi az összes jóváhagyott váltóbejegyzést.
- Nyomtatási hibaág nincs; a szimuláció a nyomtatást mindig sikeresnek tekinti.
- A normál állapot `TESZT` nevet mutat, a kezdő üzemmód `FORINT`.
- A véglegesítési művelet hibamentességi és ismételt meghívási esetei teszteltek; nincs félkész rekord.

## Függőségek

- `03-naprekord-tarolas-es-invariansok.md`
- `09-napnyitas-folyamat-vezerles.md`
- `10-bizonylat-generalasa.md`
- `11-blokknyomtato-elonezet.md`

## Források

- `requirements/napnyitas-requirements.md`: NAP-FR-002, NAP-FR-007, NAP-FR-008, NAP-FR-014, NAP-FR-016.
- `utmutato/Neon_Kezelesi_utasitas_page-0018.jpg`
