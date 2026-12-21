# Projektutasítások

## Cél

Ez egy Windowsos, WPF és C# alapú, gyakorlási célú FisCat Neon+ pénztárgép-szimulátor. A `utmutato/` könyvtár a kézikönyv 49 JPEG-oldalát tartalmazza.

## Jelenlegi állapot

- A megoldás .NET 10-es WPF alkalmazásból, WPF-független `FisCatNeonSimulator.Core` projektből, xUnit unit tesztprojektből és MSTest-alapú UI-automatizálási tesztprojektből áll.
- Az állapotgép a `src/FisCatNeonSimulator.Core/RegisterStateMachine.cs` fájlban van. A napnyitás kezeli a kezdeti váltóregisztrálási kérdést, a HUF/EUR-választást, az összegbevitelt, az ismételhető váltórögzítést, a véglegesítést és a normál állapotot. Kezdeti „Nem” esetén a WPF figyelmeztető ablakot mutat; mindkét „Nem” ág véglegesíti a napot.
- A HUF-bevitel egész szám, az EUR legfeljebb két tizedesjegyet fogad el; a „Javítás” egy utolsó karaktert töröl. A beviteli mező legfeljebb 16 karakteres: ha szükséges, vezető nullákat távolít el, egyébként elutasítja a bevitelt és Windows-hibaüzenetet mutat. A pénznemenkénti összegkorlát 10 000 000.
- A `Fel / +%` (7. billentyű) és `Le / -%` (15. billentyű) lépteti a kijelölést; a lista szélein a navigáció nem fordul körbe. A bal alsó `TÖRLÉS` gomb (33. billentyű) röviden megszakítja a napnyitást, hosszan nyomva be- és kikapcsol. A bekapcsoláshoz használt nyomva tartás 1 másodperc; ezt az időtartamot a kézikönyv nem specifikálja.
- A WPF felület az állapotgép kijelzőmodelljét rajzolja ki; a 40 billentyű képei a `src/FisCatNeonSimulator/Assets/Keyboard/` beágyazott resource-ai.
- A napnyitás `TESZT` pénztárossal és `FORINT` kezdő üzemmóddal véglegesít. A Core injektált időforrásból számítja a budapesti dátumot/időt, és legfeljebb 32 karakteres sorokból készíti a bizonylatot; a WPF blokknyomtató-előnézetben jeleníti meg. A „NAV ELLENŐRZŐ KÓD” felirat után kizárólag helyi szimulációs érték szerepel, külső NAV- vagy adóügyi kapcsolat nincs. Következő viselkedés hozzáadásakor előbb nézd meg a `utmutato/Neon_Kezelesi_utasitas_page-0049.jpg` állapot-/menütérképét és az adott funkció kézikönyvi leírását, majd a logikát a Core-ban, célzott tesztekkel együtt bővítsd.
- Sikeres napnyitás után egyszerű, HUF-alapú értékesítés végezhető: a beírt árat gyűjtőgomb rögzíti, ugyanazon gyűjtő ismételt megnyomása megismétli az utolsó tételt, a `Készpénz/Összesen` és a `Bankkártya` gomb lezárja a nyugtát. Készpénznél a végösszeg kerekítése és a kerekítési különbözet is megjelenik; a bankkártyás nyugtán nincs visszajáró sor. A nyugta- és napnyitási sorszámot a Core memóriában kezeli.

## Irányelvek

- Új funkcióknál a kézikönyv az elsődleges forrás. A kézikönyv alapján hozott viselkedési döntéseknél hivatkozz az érintett oldalszámra vagy fájlnévre; olvashatatlan vagy nem egyértelmű részletet ne találj ki.
- A `FisCatNeonSimulator.Core` tartalmazza a pénztárgép szabályait és állapotát, és maradjon WPF-független. A WPF projekt felel a felületért és a felhasználói interakciókért.
- Új üzleti logikához adj célzott xUnit tesztet a `FisCatNeonSimulator.Tests` projektben. A tesztek legyenek determinisztikusak.
- A WPF-felhasználói folyamatokat a `FisCatNeonSimulator.UiAutomation.Tests` projektben, a meglévő workflow-tesztektől különálló UI-tesztosztályokban fedd le.
- A felhasználónak szóló szöveg legyen magyar; a kód elemei és elnevezései angolul készüljenek.
- Ez oktatási szimulátor: ne kapcsolódjon valódi pénztárgéphez, fizetési vagy adóügyi szolgáltatáshoz.
- A `utmutato/` képeit őrizd meg eredeti formájukban; ne szerkeszd vagy távolítsd el őket.
- Új csomagfüggőséget csak indokolt esetben adj hozzá.

## Ellenőrzés

Változtatás után futtasd:

```powershell
dotnet build FisCatNeonSimulator.slnx
dotnet test FisCatNeonSimulator.slnx
```

A célzott xUnit-tesztek a Core állapotgépet, a napnyitási pénzbevitelt, az értékesítési folyamatot, a véglegesítést, a bizonylat tartalmát és formázását, valamint a naprekordok invariánsait fedik le. A külön UI-automatizálási tesztek a napnyitási és értékesítési felhasználói folyamatokat ellenőrzik.
