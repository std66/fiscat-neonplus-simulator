
# Egyszerű értékesítés - Követelményspecifikáció
## A dokumentum konvenciói
### Kijelző példaadatok
Minden `_` karakter üres karaktert jelent a kijelzőn.
### Gyűjtő gombok
A pénztárgép billentyűzetének alábbi gombjai minősülnek gyűjtőgombnak:
[Gyűjtő 1/A, Gyűjtő 2/B, ..., Gyűjtő 10/J]
## Előfeltételek
Értékesíteni a pénztárgép nyitott állapotában lehet, sikeres napnyitás után.
## Az értékesítés folyamata
Az értékesítés kezdőállapota egy olyan állapot, amelyben nincs aktív nyitott értékesítés. Ebben az állapotban a pénztárgép várakozik az első termék felvitelére. Ilyenkor a kijelzőn az alábbi információ látható és a pénztárgép egy szám bevitelére várakozik:
```
Pénztáros:TESZT_
________________
________________
_______________0
```
Az értékesítés akkor kezdődik meg, amikor a felhasználó rögzítette az első terméket. Alapértelmezetten mindig HUF módban történik az értékesítés, az eurós értékesítés későbbi feladat szkópja lesz. A termék akkor kerül rögzítésre, amikor
1. A felhasználó a billentyűzeten megadta a termék árát
2. A felhasználó megnyomta az egyik gyűjtőgombot, amely gyűjtőbe a terméket helyezni szeretné. Ez azt jelenti, hogy abból a termékből egy darabot vásárolt a vásárló.

Az első termék rögzítésével a blokknyomtató megjelenítőjének tartalma törlődik és egy új nyugta kerül nyomtatásra. A nyugta az értékesítési folyamat során folyamatosan bővülni fog, majd az értékesítés befejezésével záródik le. A nyugta az értékesítés megkezdésekor és az első, például 1500 Ft-os termék 3/C gyűjtőbe helyezése után az alábbi adatokat tartalmazza:
```
      [vállalkozás adatai]

----------   NYUGTA   ----------

GYŰJTŐ 3               1 500 C00
```

A `GYŰJTŐ 3` azért szerepel ott, mert a 3/C gyűjtőbe lett helyezve a termék. A `C00` a C gyűjtőt jelenti, két darab 0 hozzáfűzésével. Az ár ezres elválasztóval van feltüntetve.

A termék rögzítését követően:
1. Ha az első termék kerül rögzítésre, az értékesítési folyamat és a nyugta meg lett nyitva.
2. A pénztárgép rögzíti a nyugtára a rögzített termék adatait.
3. A kijelző megjeleníti a legutóbbi 4 rögzített terméket. A pénztárgép kijelzői alulról kerülnek feltöltésre, alul a legutóbb hozzáadott termék gyűjtőjének és árának feltüntetésével.
```
________________
________________
GYŰJTŐ5____600Ft
GYŰJTŐ4__1 500Ft
```

4. A pénztárgép, miközben a kijelzőjén az utolsó 4 rögzített terméket mutatja, közben arra várakozik, hogy az alábbiak valamelyike történjen:
   a. új terméket kezdjen el felvinni a felhasználó. Amint a felhasználó megnyomja valamelyik számbillentyűt (a példában a 6-ost), a kijelzőn megjelenik a termék árának rögzítését kérő képernyő, és folytatódik az új termék rögzítése:
```
Pénztáros:TESZT_
________________
________________
_______________6
```
   b. ugyanannak a gyűjtő gombnak ismételt megnyomására ugyanaz a termék ismételten értékesítésre és rögzítésre kerül ugyanabban a gyűjtőben, ugyanígy egy darabot jelentve.
   c. a felhasználó lezárja a nyugtát a Készpénz/Összesen vagy a Bankkártya (a Készpénz feletti gomb) gombbal. Ebben az esetben a blokkra az alábbi adatok nyomtatódnak, ezzel zárva a nyugtát és az éppen nyitott értékesítést:
```
--------------------------------
ÖSSZESEN:               2 100 Ft
--------------------------------
KÉSZPÉNZ:               2 100 Ft
VISSZAJÁRÓ:                 0 Ft
PÉNZTÁROS:                 TESZT

NYUGTASZÁM:          0001/000001
2026.12.21.                15:30

    NAV ELLENŐRZŐ KÓD: 1A5BE    
          AP A00000000
```
Bankkártyás fizetési mód esetében a VISSZAJÁRÓ sor nem kerül nyomtatásra.
Készpénzes fizetés esetén: Amennyiben a végösszeg nem 0-ra vagy 5-re végződik, kerekítést kell alkalmazni. 1-2-re és 8-9-re végződés esetén 0-ra, 3-4-re és 6-7-re végződés esetén 5-re kell kerekíteni. Ilyenkor a nyugtán a KÉSZPÉNZ sor után meg kell jeleníteni egy KEREKÍTÉS sort azzal az összeggel, amennyivel kerekítettünk.

A nyugtaszám formátuma: [nyugta sorszáma]/[napnyitás sorszáma]. Mindkét szám inkrementális.
A NAV ellenőrző kód véletlenszerűen generált 5 jegyű hexadecimális szám, amivel nem kell foglalkozni.

Az értékesítés lezárásával a pénztárgép továbbra is nyitott állapotban marad és az értékesítés kezdőállapotára áll vissza.

## Adattárolási elvárások
Memóriában a napnyitás sorszámát tárolni kell, ha ez még nem történik meg. A napnyitáshoz tartozó értékesítéseket annak összes adatával együtt tárolni kell.

## Követelményelemzés – tisztázott kérdések
- Készpénzes fizetéskor nem kell megadni az átadott összeget: a vásárló pontosan a kerekített végösszeget fizeti. A visszajáró-számítás nem része ennek a feladatnak, ezért a bizonylaton a visszajáró 0 Ft.
- Készpénzes fizetésnél a `KÉSZPÉNZ` sor a kerekített végösszeget mutatja, a `KEREKÍTÉS` sor pedig az eredeti végösszeghez viszonyított előjeles különbözetet.
- A nyugtaszám első része, a nyugta sorszáma, minden sikeres napnyitáskor újraindul; a második rész a napnyitás növekvő sorszáma.
- Árbevitel közben a `Javítás`, `TÖRLÉS` és egyéb gombok a meglévő beviteli módok és gombok viselkedését követik, ahol az alkalmazható.
