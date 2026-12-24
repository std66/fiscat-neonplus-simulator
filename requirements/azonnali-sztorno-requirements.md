# Azonnali sztornó – követelményelemzés

## Cél és hatókör

Értékesítés közben a kezelő a `Javítás` gombbal sztornózhassa az utoljára még nem sztornózott terméktételt. A sztornó nem törli a tételt a nyugtáról: a nyugtán új, `SZTORNÓ` megjelölésű negatív tételként jelenik meg. A művelet után az értékesítés folytatható, így a javított árú termék új tételként rögzíthető.

Ez a funkció kizárólag a szimulátor memóriabeli nyugtáját és kijelzőjét módosítja; valós pénztárgéphez, fizetési vagy adóügyi szolgáltatáshoz nem kapcsolódik.

## Források és bizonyítékok

- `utmutato/Neon_Kezelesi_utasitas_page-0020.jpg` (6.2.2, „Azonnali sztornó”): a Javítás gombbal az utoljára felvett tétel sztornózható; a kézikönyv ezt megkülönbözteti a már lezárt nyugta normál sztornózásától.
- `utmutato/Neon_Kezelesi_utasitas_page-0019.jpg`: a mennyiséges tétel műveletsora mennyiség, `X`, egységár, majd gyűjtő.
- `utmutato/Neon_Kezelesi_utasitas_page-0012.jpg` és `utmutato/img/img111.jpg`: billentyűzet- és gombábra, a Javítás/Sztornó gomb azonosításához.
- `utmutato/Neon_Kezelesi_utasitas_page-0035.jpg` (7. ábra): sztornót tartalmazó nyugtaminta. A mennyiségi sora `-1 DB X 10 000 FT`, a gyűjtő sora pedig negatív összeget mutat.
- `utmutato/Neon_Kezelesi_utasitas_page-0032.jpg` és `page-0033.jpg`: hibajelzési táblázat; szerepel benne az „Érvénytelen sztornó”, de nem határozza meg részletesen, hogy értékesítés közben mely állapotokban kell ezt jelezni.
- `utmutato/Neon_Kezelesi_utasitas_page-0049.jpg`: a menü-/állapottérkép áttekintve; a sztornó a normál értékesítési művelet része, nem külön menüfolyamat.
- `video/TARTALOMJEGYZEK.md` és `video/Értékesítés menete Cashbox Base ⧸ Fiscat Neon pénztárgépen - pénztárgépem.hu [teFJ2hPwK9A].txt`: a „Tételek törlése” fejezet a `02:00–02:51` szakaszra esik. A transzkript szerint a Javítás az utolsó tétel törlésére használható, és ismétléssel korábbi tételek is elérhetők.
- `video/Értékesítés menete Cashbox Base ⧸ Fiscat Neon pénztárgépen - pénztárgépem.hu [teFJ2hPwK9A].webm`, `02:00–02:51`: a releváns képkockákat áttekintettük. A felvételen Cashbox feliratú készülék látható, a kijelző apró részletei nem olvashatók ki biztosan; ezért az nem igazolja a Fiscat Neon kijelzőjének pontos szövegét vagy igazítását.

**Megerősített bizonylatforma:** a sztornózott mennyiség negatív előjellel jelenik meg a kézikönyv 35. oldalán látható mintának megfelelően. A gyűjtősor teljes összege szintén negatív.

## Előfeltételek és állapot

- A pénztárgép sikeresen napot nyitott, és normál értékesítési állapotban van.
- A sztornó egy nyitott nyugta korábban rögzített terméktételét érinti.
- A példák HUF-értékesítésre és a 3/C, azaz `GYŰJTŐ 3` gyűjtőre vonatkoznak.
- A sztornó teljes tételre érvényes: egy darabos tételnél az egy darab teljes árát, mennyiséges tételnél a teljes mennyiség teljes sorértékét kell ellensúlyozni.

## Műveleti folyamat

1. A kezelő megadja a termék árát, majd megnyomja a kívánt gyűjtőgombot. Ezzel a tétel rögzül a nyugtán.
2. Ha a kezelő az imént rögzített tételt sztornózni kívánja, megnyomja a `Javítás` gombot.
3. A nyugtán marad az eredeti tétel, és új sztornótétel kerül rögzítésre az eredeti tétel teljes értékével, negatív előjellel.
4. A kijelzőn a sztornó művelet és a negatív összegű gyűjtősor jelenik meg a lentebb megadott minta szerint.
5. A sztornó után a kezelő folytathatja az értékesítést: megadhatja a javított termékárat, majd azt új terméktételként rögzítheti.

### Egy darabos tétel

Ha nincs `X`-szel megadott mennyiség, a rögzített tétel mennyisége 1. Egy 500 Ft-os tétel sztornója `-500 Ft`.

### Mennyiségi szorzóval rögzített tétel

Ha a kezelő mennyiséget, `X`-et, egységárat és gyűjtőt ad meg, a sztornó az összes darabra vonatkozik. Például 3 × 150 Ft esetén a bizonylaton a mennyiségi sor `-3 DB X 150 Ft`, a gyűjtősor összege pedig `-450`.

## Elvárt kijelző

A példában a felhasználói műveletek nyomán a kijelzőn egymás után látható a rögzített tétel, a sztornó jelzése, majd a negatív érték:

```text
GYŰJTŐ 3     500 Ft
Sztornó
GYŰJTŐ 3    -500 Ft
```

A sztornó kijelzésekor a korábban megjelenített információk két sorral feljebb tolódnak. A harmadik sorban a `Sztornó` felirat, a negyedik sorban a sztornózott tétel gyűjtője és negatív ára látható. A mennyiséges sztornó kijelzője a teljes, mennyiséggel számított sorértéket mutatja negatív előjellel; például 3 × 150 Ft esetén `GYŰJTŐ 3    -450 Ft`. A gyűjtőnév és az összeg a kijelző szélességén belül, konzisztens paddinggal legyen igazítva.

## Elvárt nyugta

Az eredeti tétel nem törlődik és nem íródik át. A sztornóról külön, jól felismerhető blokk készül `SZTORNÓ` fejléc alatt. A gyűjtősor összege negatív; a sorszövegek és összegek paddinggal legyenek igazítva a meglévő nyugtaformátumhoz.

**Egy darabos, 500 Ft-os tétel sztornója:**

```text
SZTORNÓ
 -1 DB X 500 Ft
GYŰJTŐ 3    -500 C00
```

**Három darab, darabonként 150 Ft-os tétel sztornója:**

```text
SZTORNÓ
 -3 DB X 150 Ft
GYŰJTŐ 3    -450 C00
```

Az első sor a sztornózott termék negatív darabszámát és egységárát jelzi; a következő sor a sztornó gyűjtőjét és negatív sorösszegét. A `C00` a C gyűjtő kódja, a meglévő nyugtaformátum szerint.

## Követelmények

- A Javítás gomb az értékesítés közben sztornózza az utoljára felvett, még nem sztornózott terméktételt, nem pedig egyszerűen eltávolítja a nyugtáról.
- Egy tétel legfeljebb egyszer sztornózható; a sztornózott tétel maradjon visszakereshető a nyugta előzményeiben.
- A sztornó összegét a tétel rögzített mennyiségéből és egységárából kell kiszámítani, majd negatív értékként kell rögzíteni. Egy darabos tételnél a mennyiség 1.
- A sztornó ugyanazt a gyűjtőt használja, mint az eredeti tétel.
- A Javítás minden megnyomása a legutoljára felvitt, még nem sztornózott tételre vonatkozik. A már sztornózott tételeket át kell ugrani: ha N még nem sztornózott termék van, az első megnyomás az N.-et, a következő megnyomás az N−1.-et sztornózza.
- A sztornózás nem zárja le a nyugtát és nem szakítja meg az értékesítést. Javított ár új, külön terméktételként rögzíthető.
- A kijelzőn a sztornó jelzése és a negatív teljes összeg jelenjen meg megfelelő igazítással.
- Sztornó megjelenítésekor az addig kijelzett információk két sorral feljebb tolódnak; a harmadik sor a `Sztornó` felirat, a negyedik sor a sztornózott tétel negatív összeggel.
- A nyugtán `SZTORNÓ` fejlécű bejegyzés mutassa a negatív sztornózott darabszámot és az egységárat, majd a negatív összegű gyűjtősort a felhasználói példák szerinti formátumban.
- A mennyiséges tétel sztornója minden rögzített darabra vonatkozik; részleges sztornó nem része ennek a követelménynek.
- A Core felel az üzleti szabályért, a nyugta-/kijelzőmodellért; a WPF csak megjeleníti az állapotot és továbbítja a kezelői műveletet.
- A funkció teljesen helyi, determinisztikus szimuláció marad, külső pénztárgép-, fizetési vagy adóügyi integráció nélkül.

## Elfogadási feltételek

1. Nyitott értékesítésben a kezelő 500 Ft-ot rögzít a 3/C gyűjtőbe, majd megnyomja a Javítás gombot. A nyugta megőrzi az eredeti tételt, és sztornót rögzít `SZTORNÓ`, `-1 DB X 500 Ft`, valamint `GYŰJTŐ 3    -500 C00` sorokkal.
2. Az egy darabos sztornó kijelzőjén a kért logikai sorrend és előjelek látszanak: `GYŰJTŐ 3     500 Ft`, `Sztornó`, `GYŰJTŐ 3    -500 Ft`. A szöveg nem lóg túl a kijelző szélességén, a gyűjtő és az összeg igazítása megfelelő.
3. A sztornó után a kezelő 600 Ft-ot ad meg, és a 3/C gyűjtővel új tételt rögzít. Az új tétel `+600` értékkel jelenik meg, az előző 500 Ft-os tétel és `-500` sztornója változatlanul szerepel a nyugtán.
4. Három darab, egyenként 150 Ft-os tétel Javítás gombbal történő sztornója egyetlen teljes sztornót rögzít: a mennyiségi sor `-3 DB X 150 Ft`, a gyűjtősor pedig `-450 C00`.
5. A sztornó nem változtatja meg más, korábban rögzített termékek értékét vagy gyűjtőjét, és nem zárja le a nyugtát.
6. Nincs olyan rögzített terméktétel, amely sztornózható. A Javítás no-op: nem jelenik meg sztornósor, a kijelző és a nyugta nem változik, és hibaüzenet sem jelenik meg.
7. Több, még nem sztornózott termék esetén minden Javítás a legutoljára felvitt, még nem sztornózott tételt sztornózza. Így N. termék után az első megnyomás sztornózza az N.-et, a második az N−1.-et; egy tételhez legfeljebb egy sztornó jön létre.
8. Az összegek negatív előjelesek maradnak, ezres elválasztásuk és paddingjuk a meglévő nyugtaformátummal egységes.

## Határok

- A sztornó kizárólag sikeresen rögzített terméktételre vonatkozik; az összeg a tárolt mennyiségből és egységárból számítandó, nem az éppen szerkesztett beviteli értékből.
