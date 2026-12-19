# 10 – Napnyitási bizonylat generálása

## Cél

Állíts elő pontos, történetileg megőrizhető napnyitási bizonylatot a sikeres folyamat adataiból.

## Feladat

- A Core-ban készíts WPF-független bizonylatmodellt vagy renderert a megadott minta szövegezésével és változó adatmezőivel.
- Tüntesd fel többek között a `NAPNYITÁS` címet, `FORINT` kezdő üzemmódot, dátumot/időt és a pontos `NEM ADÓÜGYI BIZONYLAT` jelölést.
- Mivel a szimulátor nem kapcsolódik NAV-hoz vagy adóügyi szolgáltatáshoz, a mintában szereplő NAV-ellenőrző kód helyén egyértelműen szimulált értéket tüntess fel.
- `KÉSZPÉNZ` sort csak pozitív összegű pénznemhez készíts; kihagyott vagy nulla összeghez ne nyomtass nullás sort.
- EUR összeget vesszővel és pontosan két tizedesjeggyel, HUF összeget egész forintként formázz.
- A bizonylat a sikeres naprekord változatlan pillanatképeként legyen eltárolható. Ne csatlakozz NAV-hoz vagy más külső szolgáltatáshoz.

## Elfogadási feltételek

- Tesztek ellenőrzik a mintaszöveg kötelező elemeit, a futásidejű mezőket, az EUR-formátumot és a feltételes pénzsorokat.
- A váltópénz kihagyásakor nincs `KÉSZPÉNZ` sor; kizárólag pozitív egyetlen pénznem esetén pontosan egy ilyen sor van.
- A bizonylat adatai a megnyitott naphoz rendelhetők, és később változatlanul visszaolvashatók.

## Függőségek

- `01-napnyitas-domainmodell.md`
- `02-tarolasi-es-idoalap-dontes.md`

## Források

- `requirements/napnyitas-requirements.md`: NAP-FR-007, NAP-FR-013, NAP-FR-017; „Napnyitási bizonylat – elvárt kimenet”.
- `utmutato/kepek/napnyitas.jpg`
- `utmutato/Neon_Kezelesi_utasitas_page-0017.jpg`
