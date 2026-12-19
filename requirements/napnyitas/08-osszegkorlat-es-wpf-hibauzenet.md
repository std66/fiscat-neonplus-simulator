# 08 – Összegkorlát és WPF-hibaüzenet

## Cél

Érvényesítsd a pénznemenkénti 10 000 000-es felső határt, és jelenítsd meg a kért WPF-hibaablakot túllépéskor.

## Feladat

- HUF-nál legfeljebb 10 000 000 HUF, EUR-nál legfeljebb 10 000 000,00 EUR érték legyen elfogadható.
- A határérték maradjon érvényes; az azt meghaladó összeg ne legyen jóváhagyható.
- A Core jelezze explicit módon a limit túllépését; egy natív Windows-hibaablak jelenik meg pontosan ezzel a szöveggel: „A szimulátor legfeljebb 10 000 000 összeg kezelését támogatja.”
- A hibaablak ne legyen a 4×16-os kijelződialógus része.

## Elfogadási feltételek

- Mindkét pénznem határértéke elfogadott, az eggyel/legkisebb egységgel nagyobb érték elutasított.
- Túllépéskor a hibaablak pontos szövege jelenik meg, és a hibás érték nem kerül mentésre.
- A validáció Core-tesztelt, a WPF visszajelzés pedig a meglévő UI-rétegben van.

## Függőségek

- `07-pontos-osszegbevitel.md`

## Források

- `requirements/napnyitas-requirements.md`: NAP-FR-019, NAP-FR-020.
