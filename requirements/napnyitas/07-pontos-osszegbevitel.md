# 07 – Pontos HUF/EUR összegbevitel

## Cél

Valósítsd meg a pénznemfüggő összegbevitel Core-logikáját a napnyitás NumberInputDialog állapotaként.

## Feladat

- HUF esetén csak számjegyeket fogadj el; EUR esetén számjegyeket és az egészrész után egyszer bevihető vesszőt, majd legfeljebb két tizedesjegyet.
- A bevitelt szövegként gyűjtsd, és jóváhagyáskor alakítsd át a pontos pénzmodellre a kiválasztott pénznem szabályai szerint.
- A Javítás egy utolsó beírt számjegyet töröljön, ne a teljes bevitelt.
- A jóváhagyás előtti érték ne kerüljön a naprekordba.
- A vessző Javítás-gombbal történő eltávolításának és a lezáró vessző elfogadásának viselkedése nincs specifikálva: ezeket ne találgasd, hanem a megvalósítás előtt rögzítsd döntésként vagy kérj pontosítást.

## Elfogadási feltételek

- A HUF nem fogad el tizedeselválasztót; az EUR a megengedett formában legfeljebb két tizedesjegyet enged.
- A Javítás legfeljebb egy utolsó számjegyet töröl, üres bevitelnél biztonságosan nem változtat.
- Hiba vagy elutasított bevitel nem módosít jóváhagyott váltóbejegyzést.
- A határesetek és pénzkonverziók determinisztikus Core-teszttel fedettek.

## Függőségek

- `01-napnyitas-domainmodell.md`
- `06-valtopenz-kategoria-valasztas.md`

## Források

- `requirements/napnyitas-requirements.md`: NAP-FR-011, NAP-FR-013, NAP-FR-018; „Dialógustípusok”.
