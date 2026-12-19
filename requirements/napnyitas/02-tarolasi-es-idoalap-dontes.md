# 02 – Tárolási és időalap-döntés

## Cél

Rögzítsd a naprekordok folyamaton belüli megőrzésének, visszakeresésének és a dátum/idő előállításának konkrét megoldását, mielőtt ezekre épülő implementáció készül.

## Feladat

- A naprekordok és az aktív nap nyilvántartása kizárólag memóriában, az aktuális process életciklusára maradjon meg. Minden új process üres nyilvántartással indul; tartós tárolás és újraindítás utáni visszaállítás nem készül.
- Az időforrás a rendszeróra UTC időpontja legyen. A Core a `Europe/Budapest` időzónával számítsa a magyar helyi dátumot/időt; a napnyitás és a későbbi napzárás időpontja is ebből az időforrásból származzon. Az üzleti dátum a napnyitás pillanatában érvényes helyi naptári dátum, és helyi éjfélkor vált.
- A Core üzleti logikája injektált .NET `TimeProvider`-t használjon; a WPF kompozíciós réteg adja át a `TimeProvider.System` példányt. A Core végezze az időzóna-konverziót és az üzleti dátum meghatározását, a WPF ne számítson üzleti időt.
- Tárolási absztrakció vagy új csomagfüggőség nem szükséges; a Core memóriabeli nyilvántartása felelős a folyamaton belüli invariánsokért és történetért.
- A döntést rögzítsd ebben a specifikációban és a kapcsolódó követelményekben.

## Elfogadási feltételek

- A specifikáció kimondja, hogy a naprekordok csak a process életciklusa alatt élnek, új process tiszta nyilvántartással indul.
- A magyar időzóna, UTC időforrás és helyi naptári üzleti dátum szabálya egyértelmű és tesztelhető; a domainlogikában nincs rejtett közvetlen rendszeróra-hívás.
- A Core és WPF időkezelési felelőssége egyértelmű; nincs szükségtelen tartós tárolási réteg vagy csomagfüggőség.
- A választás nem kapcsolódik külső pénztárgéphez, fizetési vagy adóügyi szolgáltatáshoz.

## Függőségek

- `01-napnyitas-domainmodell.md`

## Források

- `requirements/napnyitas-requirements.md`: „Üzleti dátum és megnyitás időpontja”, „Folyamaton belüli pénztárgép-nyilvántartás és invariánsok”.
