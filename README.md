# FisCat Neon+ pénztárgép-szimulátor

Gyakorlási célú, Windowsos WPF alkalmazás a FisCat Neon+ pénztárgép működésének szimulálására. A szimulátor támogatja a napnyitást és az egyszerű, HUF-alapú értékesítést; további pénztárgép-funkciók fejlesztés alatt állnak.

![FisCat Neon+ pénztárgép-szimulátor képernyőkép](docs/img/readme_screenshot.png)

## Követelmények

- Windows
- .NET 10 SDK
- WPF fejlesztési támogatás (például Visual Studio „.NET asztali fejlesztés” workload)

## Fordítás, tesztelés és futtatás

```powershell
dotnet build FisCatNeonSimulator.slnx
dotnet test FisCatNeonSimulator.slnx
dotnet run --project src/FisCatNeonSimulator/FisCatNeonSimulator.csproj
dotnet run --project src/FisCatNeonSimulator/FisCatNeonSimulator.csproj -- --stay-on-top
```

## Felépítés

- `src/FisCatNeonSimulator/` – WPF felület
- `src/FisCatNeonSimulator/Assets/Keyboard/` – a kézikönyv 12. oldaláról kivágott, beágyazott billentyűképek
- `src/FisCatNeonSimulator.Core/` – WPF-től független szimulációs logika
- `tests/FisCatNeonSimulator.Tests/` – xUnit tesztek
- `tests/FisCatNeonSimulator.UiAutomation.Tests/` – MSTest-alapú WPF UI-automatizálási tesztek
- `utmutato/` – a kézikönyv 49, oldalankénti JPEG-képe

A kézikönyv az új szimulációs viselkedések elsődleges forrása. A fejlesztési és AI-agent útmutató az `AGENTS.md` fájlban található.

A pénztárgép be- és kikapcsolása a billentyűzet bal alsó, piros `TÖRLÉS` gombjának hosszan nyomásával történik (kézikönyv, 15. oldal). A napnyitás után árbevitel és gyűjtőgomb segítségével rögzíthető tétel; az utolsó tétel ugyanazon gyűjtő ismételt megnyomásával megismételhető. A `Készpénz/Összesen` vagy a `Bankkártya` gomb lezárja az értékesítést és a nyugtát. A készpénzes fizetés kerekítési szabályait a bizonylat is feltünteti.

Az állapotgép és az értékesítési szabályok a `FisCatNeonSimulator.Core` projektben találhatók; a WPF projekt jeleníti meg a pénztárgép felületét és a nyugtát. A szimulátor nem kapcsolódik valódi pénztárgéphez, fizetési vagy adóügyi szolgáltatáshoz.
