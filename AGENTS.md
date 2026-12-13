# Projektutasítások

## Cél

Ez egy Windowsos, WPF és C# alapú, gyakorlási célú FisCat Neon+ pénztárgép-szimulátor. A `utmutato/` könyvtár a kézikönyv 49 JPEG-oldalát tartalmazza.

## Jelenlegi állapot

- A megoldás .NET 10-es WPF alkalmazásból, WPF-független `FisCatNeonSimulator.Core` projektből és xUnit tesztprojektből áll.
- Az állapotgép a `src/FisCatNeonSimulator.Core/RegisterStateMachine.cs` fájlban van. Jelenleg kezeli a `PoweredOff` és `StartupMenu` állapotot. Kikapcsolva indul; a bekapcsolás után a 4×16-os kijelzőn a `Napnyitás`, `P mód`, `Infó`, `Újraindítás` sorok jelennek meg.
- A `Fel / +%` (7. billentyű) és `Le / -%` (15. billentyű) lépteti a kijelölést. A menü elején/végén a léptetés megáll, nem fordul körbe. A kijelölt menüpont aktiválása még nincs implementálva.
- A bal alsó `TÖRLÉS` gomb (33. billentyű) hosszan nyomva be- és kikapcsol. A kézikönyv nem írja elő a nyomva tartás pontos időtartamát; a WPF felület jelenleg 1 másodpercet használ.
- A WPF felület az állapotgép kijelzőmodelljét rajzolja ki; a 40 billentyű képei a `src/FisCatNeonSimulator/Assets/Keyboard/` beágyazott resource-ai.
- A többi billentyű művelete, a menüpontok kiválasztása és a további pénztárgép-állapotok még nincsenek megvalósítva. Következő állapot vagy viselkedés hozzáadásakor előbb nézd meg a `utmutato/utmutato_page-0049.jpg` állapot-/menütérképét és az adott funkció kézikönyvi leírását, majd a logikát a Core-ban, célzott tesztekkel együtt bővítsd.

## Irányelvek

- Új funkcióknál a kézikönyv az elsődleges forrás. A kézikönyv alapján hozott viselkedési döntéseknél hivatkozz az érintett oldalszámra vagy fájlnévre; olvashatatlan vagy nem egyértelmű részletet ne találj ki.
- A `FisCatNeonSimulator.Core` tartalmazza a pénztárgép szabályait és állapotát, és maradjon WPF-független. A WPF projekt felel a felületért és a felhasználói interakciókért.
- Új üzleti logikához adj célzott xUnit tesztet a `FisCatNeonSimulator.Tests` projektben. A tesztek legyenek determinisztikusak.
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

Jelenleg 6 állapotgép-teszt fedi le a kikapcsolt állapotot, a kezdőmenüt, a ki-/bekapcsolást és a menükijelölés léptetését.
