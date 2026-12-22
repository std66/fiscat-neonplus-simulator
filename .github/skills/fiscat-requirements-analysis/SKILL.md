---
name: fiscat-requirements-analysis
description: Use for requirements analysis, feature discovery, behavior clarification, or acceptance criteria for the FisCat Neon+ cash-register simulator. Ground findings in the local Hungarian manual, its extracted images, and relevant demonstration videos/transcripts.
---

# FisCat Neon+ követelményelemzés

Feladat: a pénztárgép-funkciók működését a projektben rendelkezésre álló elsődleges forrásokból tisztázni, mielőtt követelményeket, elfogadási feltételeket vagy implementációs döntéseket rögzítesz.

## Források áttekintése

1. Olvasd el a repository gyökerében lévő `AGENTS.md` fájlt, és tartsd be a projekt határait és architekturális szabályait.
2. Keresd meg a funkciót a kézikönyv tartalomjegyzékében, amelynek oldalai:
   - `utmutato\Neon_Kezelesi_utasitas_page-0002.jpg`
   - `utmutato\Neon_Kezelesi_utasitas_page-0003.jpg`
   - `utmutato\Neon_Kezelesi_utasitas_page-0004.jpg`
   - `utmutato\Neon_Kezelesi_utasitas_page-0005.jpg`
3. Nézd át a releváns kézikönyvi oldalakat a `utmutato\Neon_Kezelesi_utasitas_page-NNNN.jpg` fájlok között. A 49 oldal képként áll rendelkezésre, ezért a képeket vizuálisan olvasd; ne feltételezd, hogy van hozzájuk szöveges OCR. Állapotváltást vagy menünavigációt érintő funkciónál a `utmutato\Neon_Kezelesi_utasitas_page-0049.jpg` állapot-/menütérképét is vizsgáld meg.
4. A `utmutato\img\` könyvtárban keresd meg és nézd át az adott funkcióhoz tartozó billentyűzet-, kijelző- és bizonylatképeket. Ezek a kézikönyvi lépések értelmezését és a látható eredményt egészítik ki.
5. Olvasd el a `video\TARTALOMJEGYZEK.md` fájlt, keresd meg a funkcióhoz tartozó videót és fejezetet, majd olvasd el a videóval azonos alapnevű `.txt` transzkriptet, ha van. A tartalomjegyzék időpontjai a videó elejétől számított perc:másodperc értékek; ezekkel keresd meg a releváns jelenetet.
6. Tekintsd meg a releváns videórészletet is, ne csak a transzkriptet. Ha a videó nem nyitható meg, ezt jelezd, és ne állítsd úgy, hogy a felvételt ellenőrizted.

Ha a kézikönyv nem mutat példát a kijelző állapotára, vagy a példa nem elég részletes, célzottan keresd meg a videó releváns részében, mi látható a pénztárgép kijelzőjén. Az így megállapított szöveget vagy állapotot a videó pontos időtartományával hivatkozd; ha a felvételből sem olvasható ki, jelöld nyitott kérdésként.

Nem szükséges minden elemzési feladatnál mind a 49 kézikönyvoldalt és minden videót végignézni: vizsgáld meg a releváns funkciót, annak hivatkozott oldalait, képeit és videófejezetét, valamint a szomszédos vagy kapcsolódó lépéseket, ha azok befolyásolják a folyamatot. Ne feltételezd, hogy minden videóhoz tartozik transzkript.

## Források értelmezése

- A kézikönyv írja le elsődlegesen a pénztárgép elvárt működését. A videó a műveleti sorrend és a látható viselkedés kiegészítő bizonyítéka; a transzkript keresési segédlet, és tartalmazhat hibát vagy kihagyást.
- A videók Cashbox Base és/vagy Fiscat Neon készüléket is mutathatnak. Csak azt vedd át a Fiscat Neon követelmények közé, ami a kézikönyvvel vagy a felvételen egyértelműen azonosítható. A modellfüggő eltéréseket külön jelöld.
- A kézikönyv, a videó és a meglévő szimulátor viselkedése közötti eltérést ne simítsd el. A jelenlegi kód azt mutatja, mi van implementálva, nem feltétlenül azt, mi a specifikáció.
- Olvashatatlan, hiányzó vagy ellentmondásos részletből ne következtess biztos működésre. Különítsd el a forrásból igazolt tényt, a következtetést és a nyitott kérdést; ha a bizonytalanság érdemben befolyásolja a viselkedést, kérj tisztázást.
- A felhasználó által kért funkciót a projekt oktatási szimulátor jellegéhez igazítsd: ne tervezz valódi pénztárgép-, fizetési vagy adóügyi szolgáltatáshoz kapcsolódást.

## Eredmény

Az elemzésben foglald össze a releváns folyamatot és a követelményeket legalább az alábbiak szerint:

- indító művelet, előfeltételek és az érintett állapotok;
- billentyűk vagy felhasználói műveletek sorrendje, választási ágak és ismételhető lépések;
- beviteli formátumok, korlátok, javítás és elutasítás;
- megszakítás, visszalépés, hibás vagy hiányzó adat kezelése;
- kijelzőn, bizonylaton vagy más kimeneten megjelenő eredmény;
- a nem tisztázott vagy források között eltérő viselkedések.

Minden érdemi, forrásalapú viselkedési állításhoz adj visszakereshető hivatkozást: kézikönyvnél oldalszámot vagy pontos fájlnevet, videónál a fájl nevét és a tartalomjegyzék szerinti időtartományt; transzkriptnél a fájl nevét. Ne állítsd, hogy egy oldalt, képet vagy videórészletet ellenőriztél, ha ténylegesen nem tudtad elolvasni vagy megtekinteni.

## Mentés

- Minden követelményelemzés teljes eredményét mentsd el Markdown-fájlként a repository `requirements\` könyvtárába, mielőtt az elemzést késznek jelented.
- A könyvtár hiányában hozd létre. Mentés előtt nézd át a meglévő fájlokat, és azonos témájú elemzés esetén a meglévő dokumentumot frissítsd ahelyett, hogy duplikátumot készítenél; más funkció dokumentumát ne írd felül.
- Új fájlnál kövesd a meglévő névadási mintát: rövid, leíró, ékezet nélküli kebab-case név és `-requirements.md` utótag, például `kovetkezo-funkcio-requirements.md`. A mentett dokumentumban legyenek benne a követelmények, az elfogadási feltételek, a nyitott kérdések és a fenti forráshivatkozások.
- A válaszban röviden jelezd a mentett fájl útvonalát.
