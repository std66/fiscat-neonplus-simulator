# 11 – Blokknyomtató bizonylat-előnézet

## Cél

Jelenítsd meg a napnyitási bizonylatot a WPF-felületen blokknyomtató-szerű előnézetként.

## Feladat

- Használj fix szélességű betűtípust.
- Tördeld a hosszabb sorokat úgy, hogy egy megjelenített sor se legyen 32 karakternél hosszabb.
- A sortörés ne csonkítson és ne veszítsen el tartalmat.
- A nézetet a Core-ban előállított bizonylatmodellből vagy változatlan renderelt pillanatképből tápláld.

## Elfogadási feltételek

- A napnyitási bizonylat olvasható előnézetként jelenik meg.
- Automatizált teszt vagy ellenőrzés igazolja, hogy minden renderelt sor legfeljebb 32 karakter és a hosszú szöveg teljes.
- A megjelenítő WPF-rétegbeli; a Core nem függ WPF-től.

## Függőségek

- `10-bizonylat-generalasa.md`

## Források

- `requirements/napnyitas-requirements.md`: NAP-FR-021; „Napnyitási bizonylat – elvárt kimenet”.
