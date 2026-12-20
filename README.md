# FisCat Neon+ pénztárgép-szimulátor

Gyakorlási célú, Windowsos WPF alkalmazás a FisCat Neon+ pénztárgép működésének szimulálására. A hardverfelület és az alapállapotok elkészültek; a további pénztárgép-funkciók fejlesztés alatt állnak.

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
```

## Felépítés

- `src/FisCatNeonSimulator/` – WPF felület
- `src/FisCatNeonSimulator/Assets/Keyboard/` – a kézikönyv 12. oldaláról kivágott, beágyazott billentyűképek
- `src/FisCatNeonSimulator.Core/` – WPF-től független szimulációs logika
- `tests/FisCatNeonSimulator.Tests/` – xUnit tesztek
- `utmutato/` – a kézikönyv 49, oldalankénti JPEG-képe

A kézikönyv az új szimulációs viselkedések elsődleges forrása. A fejlesztési és AI-agent útmutató az `AGENTS.md` fájlban található.

A pénztárgép be- és kikapcsolása a billentyűzet bal alsó, piros `TÖRLÉS` gombjának hosszan nyomásával történik (kézikönyv, 15. oldal). A `Fel / +%` és `Le / -%` gombok léptetik a kezdőmenü kijelölését (14. oldal); a többi billentyű funkciója még nincs bekötve.

Az állapotgép a `FisCatNeonSimulator.Core` projektben található. A kijelölés a menü elején és végén megáll; menüpont kiválasztása és a további pénztárgép-állapotok még nincsenek megvalósítva.
