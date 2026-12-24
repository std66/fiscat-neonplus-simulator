# Mennyiségi szorzás a termékgyűjtőben – követelményelemzés

## Cél

A pénztárgép értékesítésre kész, normál állapotában a kezelő egységárat és vásárlói darabszámot tudjon rögzíteni ugyanazon terméktételhez. A funkció valós pénztárgéppel vagy adóügyi szolgáltatással nem kapcsolódik.

## Források

- `utmutato/Neon_Kezelesi_utasitas_page-0018.jpg`: normál értékesítés és tételek hozzáadási műveletei.
- `utmutato/Neon_Kezelesi_utasitas_page-0019.jpg`: a táblázatból a mennyiséges tételhez közvetlenül azonosítható kézikönyvi leírás nem olvasható; a teljes oldalt áttekintettük.
- `utmutato/Neon_Kezelesi_utasitas_page-0012.jpg`: a fizikai billentyűzet elrendezése és a GY/ÁFA, valamint szám- és módosító gombok.
- `utmutato/Neon_Kezelesi_utasitas_page-0049.jpg`: a menü- és állapottérképet áttekintettük.
- `video/Értékesítés menete Cashbox Base ⧸ Fiscat Neon pénztárgépen - pénztárgépem.hu [teFJ2hPwK9A].txt`: a „Tételek bevitele” fejezetben a mennyiség két rögzítési módja szerepel.
- `video/Értékesítés menete Cashbox Base ⧸ Fiscat Neon pénztárgépen - pénztárgépem.hu [teFJ2hPwK9A].webm`: a Tartalomjegyzék szerint `00:10–02:00` a releváns „Tételek bevitele” szakasz. A `00:30–02:00` közötti, 10 másodperces mintavételű képkockákat áttekintettük: az értékesítési bemutató és egy 1500 Ft-os ár látszik, de a mennyiségi bevitel kijelzője nem olvasható ki biztosan. A videón Cashbox feliratú készülék látható, ezért a felvétel önmagában nem bizonyít Fiscat Neon-specifikus kijelzőviselkedést.
- **Felhasználói ellenőrzés:** a `[4] [X] [1] [00] [Gyűjtő 3/C]` billentyűsort és a nyugta, valamint kijelzőmegjelentését a megrendelői ellenőrző kérdés pontosan rögzíti.
- **Frissített kijelzőellenőrzés:** a `4`, majd `X` lenyomása után a 16 karakteres kijelzőn az egységár bevitelét a következő állapot várja:

```text
PÉNZTÁROS:TESZT
[üres sor]
X 4,000
               0
```

  A harmadik sor a szorzómódot jelzi a megadott mennyiséggel. A negyedik sor az egységár beviteli értékét jeleníti meg, kezdetben `0`-val; az egységár digitjeinek bevitelére a mező jobb oldalon nő.

## Megállapítások

### Előfeltételek

- A pénztárgépre sikeres napnyitás történt.
- A rendszer a normál értékesítési állapotban vár.
- A pénznem HUF, az egyszerű értékesítési körben EUR tétel nem része.
- Aktív nyugta lehet létező vagy üres. Üres nyugtán az első mennyiséges tétel megnyitja a nyugtát.
- A termékhez választható gyűjtő az 1/A–10/J tartomány egyik eleme.

### Műveleti módok

1. **Egységár és egy darab**
   - A kezelő megadja az egységárat.
   - Megnyomja a megfelelő gyűjtőgombot.
   - A rögzítés mennyisége alapértelmezés szerint 1 darab.

2. **Mennyiség előzetes megadása**
   - A kezelő megadja a darabszámot.
   - A kezelő megnyomja az `X` billentyűt.
   - A kezelő megadja az egységárat.
   - A kezelő megnyomja a megfelelő gyűjtőgombot.
   - A terméket a megadott darabszámmal kell rögzíteni.
   - Ellenőrző példa: `[4] [X] [1] [00] [Gyűjtő 3/C]`, vagyis 4 darab 100 Ft-os termék a C gyűjtőben.

3. **Azonos gyűjtő ismétlésével**
   - Ha a rendelés utolsó művelete a gyűjtőre helyezett termék volt, ugyanazon gyűjtő ismételt megnyomása megduplázza az utolsó sort darabszámban és növeli a sor mennyiségét 1-gyel.
   - Az ismétlés korlátlanul folytatható, amíg a rögzítés utolsó művelete ez a gyűjtő marad.
   - Példa: egy 600 Ft-os 5%-os áfagyűjtős tétel kétszeri rögzítése két darabot jelent.

Az `X` billentyű a mennyiséges bevitel szorzójelként használt műveleti gombja.

### Forrásokból igazolt és külön döntött részletek

- **Kézikönyvvel igazolt műveletsor:** mennyiség megadása (ha szükséges), `X`, ár megadása, majd gyűjtő kiválasztása. A billentyűzet `X` gombja „Szorzás / Fióknyitás” funkcióval szerepel. Hivatkozások: `utmutato/Neon_Kezelesi_utasitas_page-0018.jpg` (6.2.1.1), `page-0012.jpg` (4.1).
- **Videóval alátámasztott műveleti alternatívák:** az utolsó gyűjtőgomb ismételt megnyomása az előző sort egy darabbal növeli; a három darabos példában az egységárat egyszer kell megadni. A narráció ezt elmondja, de a videó képe nem teszi egyértelművé a darabszám megjelenítését. Hivatkozás: `video/Értékesítés menete Cashbox Base ⧸ Fiscat Neon pénztárgépen - pénztárgépem.hu [teFJ2hPwK9A].txt`, valamint a videó `00:10–02:00` fejezete.
- **Külön elfogadási döntések, nem kézikönyvből igazolt paraméterek:** 100 darabos szimulátorkorlát, túllépésnél figyelmeztetés, konkrét kijelzőszövegek és kötelező bizonylatformátum. Ezeket a requirement felhasználói elfogadási feltételei adják meg; a kézikönyvi oldalak és a videó nem igazolják ezeket a pontos értékeket vagy szövegeket.

### Ellenőrző példa: 4 darab 100 Ft-os termék a C gyűjtőben

Meghatározott felhasználói művelet:

1. Be kell ütni a darabszámot: `4`.
2. Meg kell nyomni az `X` billentyűt.
3. Be kell ütni az egységárat: `1`, majd `00`.
4. Meg kell nyomni a C gyűjtőt (`Gyűjtő 3 / C`).

A teljes billentyűsorrend: `[4] [X] [1] [00] [Gyűjtő 3/C]`.

Az eredmény egy tétel, amelyhez a mennyiség 4, az egységár 100 Ft, a sorérték pedig 400 Ft.

## Rögzítési és számítási szabályok

- A mennyiség pozitív egész szám legyen.
- `mennyiség = 0` nem használható érvényes mennyiségként.
- Az egységár bevitele után a teljes sor összege `egységár × mennyiség`.
- A részösszegbe és a fizetési végösszegbe a teljes sorérték számít bele.
- A gyűjtőválasztás továbbra is az áfagyűjtőt határozza meg; a mennyiség nem változtatja meg a gyűjtőt.
- A maximális mennyiség 100 darab.
- Ha a megadott mennyiség 100-nál nagyobb, a szimulátor jelenítsen meg Windows-natív figyelmeztető párbeszédablakot, amely közli, hogy a szimulátor ennél nagyobb mennyiséget nem támogat. A tétel ne kerüljön a nyugtára.
- Hibás vagy hiányzó mennyiség esetén nem szabad tételt rögzíteni, és nem szabad a nyugtát módosítani.
- A mennyiséges sor rögzítését követően a kijelző továbbra is az aktív nyugta legutóbbi négy tételét mutathatja, de a mennyiséget is meg kell jelenítenie vagy egyértelműen visszakereshetővé kell tennie.
- A mennyiséges bevitel közbeni törlés, javítás és megszakítás kezelése nem része ennek a funkciónak.

## Elvárt nyugtaeredmény

A nyugtán a mennyiséges termékhez rendelt gyűjtő, egységár és darabszám egyértelműen visszaolvasható legyen. A teljes sorérték számításra kerüljön.

**4 darab 100 Ft-os C-gyűjtős termék kötelező nyugtamegjelenítése:**

```text
  4 DB * 100 Ft
GYŰJTŐ 3      400 C00
```

Az első sor a darabszámot és az egységárat mutatja: `4 DB * 100 Ft`.
A második sor a teljes sorösszeget tartalmazza: `400 C00`.

## Elvárt kijelzőeredmény

Az előzetes mennyiség megadásának és az `X` lenyomásának eredménye az egységár-beviteli állapot:

```text
PÉNZTÁROS:TESZT

X 4,000
               0
```

Az első sor a pénztárost mutatja.
A harmadik sor a szorzómódot és a megadott mennyiséget mutatja.
A negyedik sor az egységárbeviteli érték, kezdetben jobbra igazított `0`.

Az aktív mennyiséges tétel kijelzőjén csak a kiszámolt teljes sorösszeg jelenjen meg:

```text
GYŰJTŐ 3    400Ft
```

Az első sor a gyűjtőt és a teljes sorösszeget mutatja.

Például `3 × 150 Ft` esetén a kijelző megfelelő paddinggal ezt mutatja:

```text
GYŰJTŐ 3      450Ft
```

## Elfogadási feltételek

- A `[4] [X]` műveletsor után a kijelző harmadik sora pontosan `X 4,000`, negyedik sora pedig jobbra igazított `0`.
- Egy darab egységárú termék rögzítésével az eddigi egyszerű értékesítés változatlanul működik.
- `[4] [X] [1] [00] [Gyűjtő 3/C]` bevitel esetén egyetlen C gyűjtős tétel jön létre mennyiséggel 4, egységárral 100 Ft és sorértékkel 400 Ft.
- A nyugtán a kötelező megjelenés: első sor `  4 DB * 100 Ft`, következő sor `GYŰJTŐ 3      400 C00`.
- A kijelzőn a kötelező megjelenés kizárólag `GYŰJTŐ 3    400Ft`, mennyiségi részlet megjelenítése nélkül.
- `3 × 600 Ft` mennyiséges bevitel esetén a sor mennyisége 3, egységára 600 Ft, sorösszege 1800 Ft.
- A `100 × egységár` szerinti felvitel elfogadható; a `101` mennyiség nem rögzíthető, figyelmeztető párbeszéd jelenik meg, és a nyugta változatlan marad.
- Az előzetes mennyiségi bevitel és az azonos gyűjtő ismételt megnyomása két eltérő beviteli mód, de mindkettő ugyanahhoz az aktív nyugtához adhat hozzá tételt.
- Az ismételt gyűjtőgomb minden ismétlése pontosan egy darabot ad hozzá az utolsó mennyiséges sorhoz.
- Ha a mennyiséget vagy a gyűjtőt módosító művelet előtt más művelet történik, az ismétlés már nem kötődhet automatikusan az utolsó sorhoz.
- Az előre megadott mennyiséges tétel megjelenik a kijelzőn és a nyugta nyitott tartalmában.
- A teljes aktív nyugta részösszege megegyezik a mennyiségekkel súlyozott sorösszegek összegével.
- Hibás mennyiség vagy számlálási túlcsordulás nem rögzíthető.
- A sikeres mennyiséges értékesítés lezárása után a pénztárgép visszatér az üres, normál értékesítési állapotba.
- A mennyiséges bevitel törlése, javítása vagy megszakítása nem kerül implementálásra ebben a feladatban.

## Döntések és scope-határok

- **Mennyiségi korlát:** legfeljebb 100 darab. A 100-at meghaladó megadott értéknél Windows-natív warning dialog figyelmeztet, hogy a szimulátor nem támogat ennél nagyobb mennyiséget; a tétel nem rögzül.
- **Törlés, javítás, megszakítás mennyiségi bevitelkor:** nem implementált funkciók, ezért jelenleg scope-on kívüliek.
