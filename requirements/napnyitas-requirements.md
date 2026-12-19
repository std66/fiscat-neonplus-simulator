# Napnyitás – követelményelemzés

## Cél és hatókör

Ez a dokumentum a pénztárgép zárt állapotából a normál, értékesítésre kész állapotba vezető **Napnyitás** folyamat követelményeit rögzíti. Tartalmazza a váltópénz rögzítésének ismételhető ágát, a folyamat végén elvárt nyugtát, a megjelenő logikai dialógustípusokat és a megrendelő által rögzített működési döntéseket.

A „dialógus” itt a pénztárgép kijelzőjén megjelenő interakciós képernyőállapotot jelenti. Nem következik belőle, hogy a WPF-felületen külön modális ablaknak kell megjelennie: a szimulátor a kijelzőmodellen keresztül jelenítse meg ezeket.

## Felhasznált források

| Forrás | Felhasználás |
|---|---|
| `utmutato/Neon_Kezelesi_utasitas_page-0017.jpg` – nyomtatott 17. oldal | Zárt állapot, Napnyitás leírása, automatikus bizonylat és megőrzési előírás, váltópénzre vonatkozó figyelmeztetés |
| `utmutato/Neon_Kezelesi_utasitas_page-0018.jpg` – nyomtatott 18. oldal | A napnyitás menüválasztásának és a váltópénz rögzítésének lépései; normál állapot kijelzője |
| `utmutato/Neon_Kezelesi_utasitas_page-0049.jpg` – nyomtatott 48. oldal | A „13. Menütérkép” napnyitási ága, kijelzővezérlő gombok |
| `utmutato/videok/01-napnyitas.webm`, 02:21-től a videó végéig | A fizikai gombnyomások, a kijelzőn látható megerősítések, választólista, összegbevitel és bizonylat vizuális ellenőrzése |
| Ugyanennek a videónak a hangsávja, 02:21-től kb. 04:39-ig | A kezelői útmutatás: menünavigáció, bérleti határidő-üzenet, a váltópénz jelentése és megszámolása, a HUF-választás és a bizonylat megőrzése/átadása |
| `utmutato/kepek/napnyitas.jpg` | A napnyitás végén nyomtatott bizonylat mintája és annak mezői |
| Megrendelői pontosítás, 2026-12-19 | Váltópénz kihagyása és összegek, kategóriák, kezelő, dialógusalapértékek, nyomtatás és bérleti üzenet viselkedése |

**Oldalszámozási megjegyzés:** a felhasználói kérés a menütérképet a 47. oldalhoz köti, de a menütérképet tartalmazó mellékelt képfájl láblécén „48. OLDAL” olvasható. A hivatkozás ezért a fájlnevet és a képen nyomtatott oldalszámot is megadja.

A kézikönyv- és nyugtaképeket, valamint a videót vizuálisan, képként/képkockaként vizsgáltam; OCR-t nem használtam. A 02:21-től induló hangsávot helyi magyar beszédfelismeréssel elemeztem. Az automatikus átirat néhány szót pontatlanul ismert fel, ezért az alábbiakban a jól érthető tartalmi információkat foglalom össze, nem tekintem az átiratot szó szerinti jegyzőkönyvnek.

## Folyamat áttekintése

### Előfeltétel és kezdőállapot

- A folyamat akkor indul, amikor a pénztárgépet bekapcsolják, vagy egy korábbi napzárás után zárt állapotba kerül.
- A pénztáros-konfiguráció és jelszavas belépés nem része a jelenlegi szimulációnak; a bejelentkezett pénztáros neve **TESZT**.
- A zárt állapot menüjében a **Napnyitás** az első elem, és alapértelmezés szerint ez van kijelölve.
- A videóban szerepel egy bérleti határidőre figyelmeztető üzenet, de a szimulátorban ilyen üzenet **nem jelenhet meg**.

### Alapfolyamat

1. A kezelő a zárt állapot menüjében kiválasztja a **Napnyitás** elemet.
2. A pénztárgép megkérdezi: **„REGISZTRÁL VÁLTÓT?”** A kérdés dialógusának kezdeti kijelölése **Igen**.
   - **Nem:** a napnyitás váltópénz-rögzítés nélkül folytatódik; ez szabályos állapot, és egyik pénznemhez sem jelenik meg `KÉSZPÉNZ` sor a nyugtán.
3. **Igen** esetén a kezelő a **HUF** vagy **EUR** kategóriát választja ki. A mintában a HUF az alapértelmezett kijelölés.
4. A kezelő megszámolja a pénztárgép melletti kasszában, illetve az adott pénztároló eszközben lévő váltópénzt, és a kiválasztott kategóriához tartozó **teljes összeget** adja meg. A videó példája 32 510 Ft készpénz; ez illusztráció, nem előírt alapérték. HUF esetén az összeg számjegyekkel adható meg. EUR esetén a számjegyekkel bevitt egészrész után a `,` gombbal tizedesvessző adható meg, majd a 0–9 gombokkal legfeljebb két tizedesjegy vihető be; kijelzéskor és nyomtatáskor mindig pontosan két tizedesjegy jelenik meg.
5. Az összeg rögzítése után a pénztárgép megkérdezi: **„REGISZTRÁL MÉG VÁLTÓT?”**
   - **Igen:** visszalép a kategória/pénznem kiválasztásához, majd újabb összeget kér. Az ismétlések száma nincs korlátozva.
   - **Nem:** befejezi a váltópénz rögzítését és lezárja a napnyitást.
   - A kérdés alapértelmezett kijelölése az adott dialóguspéldányban konfigurálható; a Napnyitásban ez **Igen**.
6. A folyamat végén automatikusan napnyitási bizonylat nyomtatódik.
7. Az üzemmód **FORINT** értékkel indul. EUR üzemmód szükséges esetén a kezelőnek azt manuálisan EURÓ-ra kell átállítania; ez külön kezelői művelet, nem következik automatikusan az EUR váltópénz rögzítéséből.
8. A napnyitás lezárása után a pénztárgép normál állapotba kerül; a kijelzőn az aktuálisan bejelentkezett pénztáros neve látható.

A vezérlés kézikönyvi/menütérképi és videós összefoglalója: a **Fel / +%** és **Le / -%** gombok mozgatják a kijelölést; a kék **Készpénz összesen** gomb választja ki/jóváhagyja az elemet. A piros alsó **TÖRLÉS** gomb a Napnyitás megszakítására szolgál: a pénztárgép visszatér a **Zárt** állapotba, és annak menüjét jeleníti meg. Számbevitel közben a **Javítás** gomb csak a legutoljára bevitt számjegyet törli. HUF-bevitelben csak számjegyek használhatók; EUR-bevitelben a `,` tizedesvessző-gomb is használható az egészrész után.

### A hangból kiegészített megfigyelések

- **02:21–03:00:** az oktató a menüben lefelé/felfelé léptetést ismerteti; a kék gomb az Enter/kiválasztás, az alsó piros gomb visszalépésre használható, illetve hiba elhárítására is szolgál.
- **03:00–03:18:** a bérleti határidő ellenőrzésére figyelmeztető képernyő csak a bérletben lévő gépeknél jelenik meg, saját gépnél nem; a bemutatott képernyőről kék vagy piros gombbal lehet továbblépni.
- **03:18–04:22:** a „váltó” a kasszában lévő váltópénz. A kezelő a teljes összeget számolja meg és rögzíti; a bemutató forintot használ, és 32 510 Ft-ot mond példaként. A készpénz lehet a kasszafiókban vagy más pénztároló eszközben (az oktató taxisoknál pénztárcát említ). Az újabb váltó regisztrálása az oktató szerint akkor kell, ha valami kimaradt.
- **04:22–04:39:** a bemutatóban a kezelő a „Nem” választással továbblép a napnyitási bizonylat nyomtatásához. Az oktató szerint a bizonylatot meg kell őrizni és a napzárási anyagokkal együtt a könyvelőnek átadni.

## Követelmények

| Azonosító | Követelmény | Elfogadási feltétel / forrás |
|---|---|---|
| NAP-FR-001 | A Napnyitás csak kikapcsolt állapotból bekapcsolás, illetve napzárás utáni zárt állapot esetén indítható. | Bekapcsolás/napzárás után a zárt állapot menü jelenik meg. Kézikönyv 17. oldal. |
| NAP-FR-002 | A pénztárgép a rögzített **TESZT** pénztáros nevével végzi a napnyitást; pénztáros-konfiguráció és jelszavas belépés nincs a hatókörben. | Sikeres napnyitás után a normál állapotban a `TESZT` név jelenik meg. Megrendelői pontosítás. |
| NAP-FR-003 | A zárt állapot menüjében a Napnyitás legyen az első, alapértelmezett kijelölés. | Belépéskor a Napnyitás látható és kijelölt. Kézikönyv 17. oldal; videó. |
| NAP-FR-004 | A Napnyitás aktiválásakor jelenjen meg a váltópénz-rögzítésre vonatkozó igen/nem kérdés. | A kijelzőn megjelenik a „REGISZTRÁL VÁLTÓT?” kérdés és két válasz; a példány kezdeti kijelölése Igen. Videó; menütérkép; megrendelői pontosítás. |
| NAP-FR-005 | Igen válasz esetén a kezelő a HUF vagy EUR kategóriát választhassa, majd a megszámolt váltópénz teljes összegét adhassa meg a pénznemhez tartozó beviteli formátumban. | A kategórialista pontosan HUF és EUR elemeket tartalmaz; kezdeti kijelölése HUF. A kiválasztás után „Összeg:” bevitel jelenik meg. A videó 32 510 Ft példája nem alapérték. HUF- és EUR-beviteli formátum: NAP-FR-018. |
| NAP-FR-006 | Egy összeg jóváhagyása után jelenjen meg az újabb váltópénz rögzítésére vonatkozó igen/nem kérdés. | „REGISZTRÁL MÉG VÁLTÓT?” jelenik meg. Igen esetén a folyamat korlátlan alkalommal visszatér a kategóriaválasztáshoz; Nem esetén lezárja a rögzítést. Az adott kérdéspéldány kezdeti kijelölése konfigurálható; itt Igen. |
| NAP-FR-007 | A napnyitás befejezésekor automatikusan nyomtatódjon napnyitási bizonylat. | A sikeres folyamat végén bizonylat készül; a minta fő mezői lentebb szerepelnek. Kézikönyv 17. oldal; `napnyitas.jpg`. |
| NAP-FR-008 | Sikeres napnyitás után a pénztárgép normál állapotba kerüljön. | A kijelzőn az aktuálisan bejelentkezett pénztáros neve jelenik meg. Kézikönyv 18. oldal; videó. |
| NAP-FR-009 | A napnyitási bizonylatot meg kell őrizni, majd a napzárási bizonylatokkal együtt a könyvelő részére át kell adni. | A videó oktatója kifejezetten elmondja, hogy a bizonylatot el kell tenni, és a napzárással együtt a könyvelőnek átadni. A kézikönyv 17. oldala a megőrzést írja elő. A szimulátorban ez oktatási emlékeztető, nem jogi tanács. |
| NAP-FR-010 | A Napnyitás megszakítható a **TÖRLÉS** gombbal; a pénztárgép ilyenkor térjen vissza a Zárt állapotba. | A folyamat és a részben megadott összegek elvetődnek; a Zárt állapot menüje jelenik meg. Megrendelői pontosítás. |
| NAP-FR-011 | Számbevitel során a **Javítás** gomb törölje a legutoljára bevitt számjegyet; a **TÖRLÉS** ne számjegyet töröljön, hanem szakítsa meg a teljes napnyitást. | Egy vagy több számjegy beírása után Javítás pontosan egy utolsó számjegyet távolít el. TÖRLÉS a Zárt menübe lép vissza. Megrendelői pontosítás. |
| NAP-FR-012 | Minden dialóguspéldány tegye konfigurálhatóvá az alapértelmezett kijelölést. | Az igen/nem dialógus alapértelmezése Igen; a zárt menüé Napnyitás, a pénznemlistáé HUF. Videó; megrendelői pontosítás. |
| NAP-FR-013 | A EUR összeg felületi és bizonylaton megjelenített formátuma vessző decimális elválasztót használjon. | A számbevitelben nincs decimális elválasztó; a megjelenítés/nyomtatás például `100,00 EUR`. |
| NAP-FR-014 | A napnyitás automatikus bizonylatnyomtatása mindig sikeres. | Nyomtatóhiba és sikertelen nyomtatási állapot kezelése nem része a szimulációnak; a lezárási folyamat a nyomtatást sikeresnek tekinti. |
| NAP-FR-015 | A szimulátorban ne jelenjen meg bérleti határidő-figyelmeztetés. | A videóban látható, bérletfüggő üzenet a szimulált folyamatból kimarad. Megrendelői pontosítás. |
| NAP-FR-016 | A napnyitás FORINT üzemmódban induljon; EUR üzemmódhoz a kezelőnek manuálisan kell EURÓ-ra váltania. | Az alapértelmezett üzemmód FORINT. Az EUR váltópénz megadása önmagában nem változtatja meg az üzemmódot. A pontos gomb-/menüút nincs a jelen követelményekben specifikálva. |
| NAP-FR-017 | A nyugtán csak a pozitív, regisztrált váltóösszegű valutákhoz jelenjen meg `KÉSZPÉNZ` bejegyzés. | HUF és EUR sor külön-külön csak akkor jelenik meg, ha az adott valuta rögzített váltóösszege nagyobb mint 0. A kihagyott vagy 0 összegű valuta sora maradjon ki; 0-s `KÉSZPÉNZ` sor nem nyomtatható. |
| NAP-FR-018 | Az EUR-váltó bevitelekor az egészrész számjegyei után a `,` billentyűvel tizedesvessző legyen bevihető, majd legfeljebb két tizedesjegy következzen. | A kijelzett és nyomtatott EUR-összeg mindig pontosan két tizedesjegyet és vesszőt használ; például `100,00 EUR`. |
| NAP-FR-019 | A rögzíthető váltóösszeg felső határa pénznemenként 10 000 000 egység. | Legfeljebb 10 000 000 HUF, illetve 10 000 000,00 EUR fogadható el. A határ feletti összegnél Windows-stílusú hibaablak jelenik meg az alábbi üzenettel. |
| NAP-FR-020 | A támogatott összegkorlát túllépésekor jelenjen meg WPF Windows-hibaablak, amely tájékoztatja a felhasználót a 10 milliós szimulációs korlátról. | Az ablak szövege: **„A szimulátor legfeljebb 10 000 000 összeg kezelését támogatja, bocsika.”**; a túllépett összeg nem fogadható el. |
| NAP-FR-021 | A blokknyomtató nyugtájának UI-megjelenítése fix szélességű betűtípust használjon, soronként legfeljebb 32 karakterrel. | A nyugta megjelenítése blokknyomtató-szerű, monospaced elrendezésű; egyetlen megjelenített sor sem lépheti túl a 32 karaktert. A hosszabb szöveget a nyomtatási elrendezésnek megfelelően sortörni kell, nem szabad levágni. |

## Nyilvántartandó állapot és adatok

A Napnyitás implementációja különítse el a **folyamatban lévő napnyitást** a **sikeresen megnyitott üzleti naptól**. A beviteli képernyő adatai önmagukban még nem jelentenek megnyitott napot. Csak a napnyitás sikeres véglegesítése hoz létre aktív napot és történeti napnyitási rekordot.

### Egy folyamatban lévő napnyitás adatai

Ezek a munkamenet-adatok a folyamat befejezéséig vagy megszakításáig szükségesek:

| Adat | Cél és szabály |
|---|---|
| Folyamatazonosító és aktuális lépés | A folyamat követhető legyen a kezdéstől a váltó-kérdésen, pénznemválasztáson és összegbevitelen át a véglegesítésig. A lépés a megfelelő dialógust határozza meg. |
| Kijelölt válasz és listaelem | Megőrzi a dialógus aktuális kijelölését. A napnyitás első megerősítésénél Igen, a pénznemlistában HUF az alapértelmezett; más dialóguspéldányok is megadhatják saját kezdeti kijelölésüket. |
| Pénznem és nyers beviteli szöveg | A NumberInputDialog a megfelelő pénznem szabályai szerint kezelje a számjegyeket és az EUR-nál használt tizedesvesszőt. A Javítás az utolsó beírt számjegyet törli. A még jóvá nem hagyott szöveg ne kerüljön a napi nyilvántartásba. |
| Jóváhagyott váltóbejegyzések | A kezelő által már jóváhagyott, pénznemhez rendelt összegeket a folyamat végéig őrizze meg, hogy a nyugta előállítható és a későbbi ismétlések nem írják felül észrevétlenül a korábbi bejegyzéseket. |
| Megszakítási állapot | TÖRLÉS esetén a teljes folyamat, a nem véglegesített bevitellel és jóváhagyott ideiglenes bejegyzéseivel együtt elvetődik; aktív nap nem jön létre, és a Zárt menü jelenik meg. |

### Sikeresen megnyitott nap adatai

A sikeres véglegesítéskor egy új, egyedi azonosítójú naprekordot kell létrehozni. Ez a rekord az aktuális folyamat korábbi napjainak visszakereshető történetéhez tartozik; az aktív nap lezárása után, a folyamat végéig meg kell őrizni. A naprekordok és a nyitott nap állapota nem tartós: az alkalmazás újraindításakor a nyilvántartás üresen indul, a korábbi folyamat rekordjai nem töltődnek vissza.

| Adat | Követelmény |
|---|---|
| Napnyitás-azonosító | Egyedileg azonosítsa ezt a megnyitási eseményt; ne a dátum legyen az egyetlen azonosító. |
| Üzleti dátum és megnyitás időpontja | A bizonylat dátumához/időpontjához és az aktuális folyamat nap-történetéhez szükséges. A rendszeróra UTC időpontja az időforrás; a Core a `Europe/Budapest` időzónában számítja a helyi időt és az üzleti dátumot. A megnyitás és a későbbi lezárás időpontja ugyanebből az injektált időforrásból származik, magyar helyi időként és az érvényes UTC-eltolással kerül a naprekordba. Az üzleti dátum a napnyitás pillanatában érvényes helyi naptári dátum, amely helyi éjfélkor vált. Az időforrás tesztekben helyettesíthető. |
| Állapot | Legalább `Open` és `Closed` állapotot különböztessen meg. A napnyitás sikeres végén `Open`; későbbi napzáráskor ugyanaz a rekord vált `Closed` állapotba, nem új napnyitási rekord keletkezik. |
| Pénztáros | A napnyitáskor rögzített pénztáros azonosítója/neve. Jelenlegi értéke `TESZT`; a történeti rekordban az akkori értéket kell megőrizni. |
| Kezdő üzemmód | Napnyitáskor `FORINT`. Az EUR váltó rögzítése nem változtat ezen. A kezelő későbbi manuális módváltása az aktív nap aktuális állapotát módosítja, a nyitáskori kezdőértéket nem írhatja át. |
| Váltóbejegyzések és pénznemenkénti összeg | A jóváhagyott HUF- és EUR-bejegyzéseket strukturáltan, pénznemkóddal és pontos összeggel tárolja; az összesített összeg pénznemenként legyen lekérdezhető. A HUF egész egység, az EUR legfeljebb két tizedesjegy. |
| Váltóregisztrálás ténye | Különböztesse meg, hogy a felhasználó kihagyta a rögzítést, vagy rögzítési folyamaton keresztül adott meg összeget. Kihagyáskor mindkét pénznem üzleti összege 0, de ez szabályos napnyitás. |
| Napnyitási bizonylat | A véglegesített naphoz tartozó bizonylat strukturált adatait vagy változatlan renderelt pillanatképét őrizze meg, hogy az aktuális folyamatban a történeti nyugta később is visszakereshető legyen. A megjelenítés monospaced, maximum 32 karakter/sor; a KÉSZPÉNZ sorok csak pozitív összegű valutákhoz szerepelnek. |
| Lezárás időpontja | A nyitáskor üres; a jövőbeli napzáráskor kitöltendő. A lezárás állapota és ideje a történeti naprekordon maradjon meg. |

Pénzösszegeket ne lebegőpontos típusban tároljunk. Pontos decimális reprezentáció vagy a pénznem legkisebb egységében tárolt egész használható; EUR esetén ez biztosítsa a legfeljebb két tizedesjegyet, HUF esetén az egész forintot. A bizonylat formázása ebből a pontos értékből történjen.

### Folyamaton belüli pénztárgép-nyilvántartás és invariánsok

- A futó alkalmazásfolyamat memóriabeli állapota tartalmazza a napnyitási rekordok **teljes, dátum szerint visszakereshető folyamaton belüli történetét**, valamint az éppen aktív nap azonosítóját (vagy ennek megfelelő lekérdezhető kapcsolatot).
- A napnyitási történet és az aktív nap állapota kizárólag az aktuális process életciklusára szól. A process leállásakor elvész; minden új process tiszta, üres nyilvántartással indul. Fájl-, adatbázis- vagy más tartós tárolás, illetve korábbi napok processzek közötti visszaállítása nem követelmény.
- **Legfeljebb egy `Open` állapotú nap lehet.** Új napnyitás véglegesítése csak akkor engedélyezett, ha nincs már aktív, nyitott nap.
- Egy időben legfeljebb egy napnyitási folyamat lehessen véglegesítésre jogosult. A kezdéskor és a véglegesítéskor is ellenőrizni kell a nyitott nap invariánsát; az ellenőrzés és a rekord létrehozása logikailag atomikus legyen, hogy két párhuzamos indítás se hozhasson létre két nyitott napot.
- A sikeres napnyitás egyetlen műveletként rögzítse a naprekordot, annak váltóadatait és bizonylatát, majd állítsa be az aktív nap hivatkozását. Félkész nap ne jelenjen meg a történetben megnyitottként.
- Napzáráskor a meglévő aktív rekord `Closed` állapotba kerüljön, lezárási időponttal; az aktív nap hivatkozása törlődjön. A korábbi naprekord megmaradjon visszakereshetően.
- A naprekord történeti adatai (nyitáskori pénztáros, dátum/idő, kezdő üzemmód, váltóbejegyzések, nyitási bizonylat) ne változzanak meg későbbi napok vagy módosított globális beállítások hatására.
- A történeti visszakeresés kizárólag a futó processen belüli napokra vonatkozik. Az alkalmazás újraindítása utáni megőrzés nem része a szimulátor követelményeinek.

**Ismételt azonos pénznem:** a „Regisztrál még váltót?” kérdés korlátlan ismétlést tesz lehetővé. A különböző alkalmak jóváhagyott bejegyzéseit ezért veszteség nélkül kell megőrizni. Azt, hogy a nyugta ezeket külön sorokban mutassa-e vagy pénznemenként összevonja, a jelenlegi követelmények nem határozzák meg; a tárolás ne kényszerítsen veszteséges felülírásra.

## Dialógustípusok

| Típus | Szerep a Napnyitásban | Megfigyelt viselkedés és követelmény |
|---|---|---|
| **MenuDialog** *(már létező)* | Zárt állapot menüje és a váltópénz kategóriáinak/pénznemeinek kiválasztása. | Függőleges lista, kijelölt elem, **Fel / +%**, **Le / -%** navigáció, kék **Készpénz összesen** jóváhagyás és piros **TÖRLÉS** visszalépés/megszakítás. A Napnyitás pénznemlistája csak HUF és EUR; alapértelmezett kijelölése HUF. |
| **ConfirmationDialog** *(új)* | „REGISZTRÁL VÁLTÓT?” és „REGISZTRÁL MÉG VÁLTÓT?” kérdések. | Igen/Nem választás; minden dialóguspéldányon beállítható az alapértelmezett kijelölés. A Napnyitás mindkét kérdésénél Igen az alapértelmezés. A váltópénz első kérdésre adott Nem válasza 0 HUF és 0 EUR értékkel folytatott szabályos napnyitást eredményez. |
| **NumberInputDialog** *(új)* | Váltópénz összegének beírása. | „Összeg:” címke. HUF: számjegyes bevitel. EUR: egészrész számjegyekkel, ezt követően `,` tizedesvessző-gomb, majd legfeljebb két tizedesjegy. A kijelzés/nyomtatás EUR-nál mindig két tizedesjegyet használ. A **Javítás** az utolsó bevitt számjegyet törli; a tizedesvessző Javítás-gombbal történő eltávolítása nincs külön specifikálva. A **TÖRLÉS** megszakítja a teljes napnyitást, visszatér a Zárt menübe. A bevihető érték felső határa 10 000 000 egység. |
| **Windows-hibaablak** *(új, WPF)* | A 10 000 000 egységes összegkorlát túllépésének jelzése. | A számbevitel nem fogadható el, és Windows-stílusú hibaablak jelenik meg a következő üzenettel: „A szimulátor legfeljebb 10 000 000 összeg kezelését támogatja, bocsika.” Ez WPF-rétegbeli hiba-visszajelzés, nem a pénztárgép 4×16-os kijelzőjének dialógusa. |

Ezek a dialógusok a Core-ban állapot-/kijelzőmodellek legyenek, a WPF réteg pedig a meglévő billentyűzet- és kijelzőmintához igazodva jelenítse meg és továbbítsa a műveleteket.

## Napnyitási bizonylat – elvárt kimenet

A `utmutato/kepek/napnyitas.jpg` minta alapján a bizonylat vizuálisan az alábbi információkat tartalmazza:

- pénztárgép-/üzletazonosító és címadatok;
- **NAPNYITÁS** cím;
- üzemmód, a mintában **FORINT**;
- rögzített készpénzösszegek és pénznemek, a mintában **1 000 FT** és **100,00 EUR**;
- dátum és idő;
- NAV ellenőrző kód;
- **NEM ADÓÜGYI BIZONYLAT** jelölés.

## Példanyugta-szöveg

A `utmutato/kepek/napnyitas.jpg` vizuális mintáján olvasható tartalom (a cégadatokat, az összegeket, dátumot, időt és ellenőrző kódot a példa konkrét értékeivel együtt megőrizve):

```text
MOZGÓBOLT TESZT KFT.
1142, BUDAPEST FUTRINKA UTCA 2
MOZGÓBOLT TESZT KFT.
, MOZGÓBOLT
ADÓSZÁM:44444444-5-13

-----NEM ADÓÜGYI BIZONYLAT-----

*******************************
          NAPNYITÁS
*******************************
ÜZEMMÓD:                 FORINT
KÉSZPÉNZ:                1 000FT
KÉSZPÉNZ:                100,00EUR

2014.08.31.                 16:15

NAV ELLENŐRZŐ KÓD:F8567
-----NEM ADÓÜGYI BIZONYLAT-----
```

A fenti tartalom a megadott mintabizonylat követelménye: a **NEM ADÓÜGYI BIZONYLAT** szöveget pontosan így kell feltüntetni. A cégadatok, összegek, dátum, idő és ellenőrző kód a minta példaértékei; a futásidejű, változó mezőket a napnyitás adataiból kell előállítani. A szimulátor oktatási célú, nem bocsát ki valódi adóügyi bizonylatot.

A mintában mind a HUF, mind az EUR váltóösszeg pozitív, ezért két `KÉSZPÉNZ` sor látható. A sorok feltételesek: csak az adott valutához **0-nál nagyobb összeggel** regisztrált váltó esetén jelennek meg. A váltó kihagyása vagy 0 összeg rögzítése esetén az adott pénznem sora elmarad; a kihagyott pénznemhez nem nyomtatunk nullás sort.

A blokknyomtató UI-előnézetét fix szélességű betűtípussal kell renderelni, legfeljebb **32 karakter/sor** szélességben. A mintanyugta ennél hosszabb sorait tördelni kell; a tartalom nem csonkolható.

A mintakép igazítását is követni kell: a cég- és címadatok, a két `NEM ADÓÜGYI BIZONYLAT` sor, a `NAPNYITÁS` cím és a `NAV ELLENŐRZŐ KÓD` sor középre igazított. A csillagkeretek teljes sorszélességűek. Az `ÜZEMMÓD:` és `KÉSZPÉNZ:` címkék balra, értékeik jobbra; a dátum balra, az idő jobbra igazított. A kód sora pontosan `NAV ELLENŐRZŐ KÓD:` felirattal készüljön. A szimulátor külső NAV-kapcsolat hiányában csak helyben előállított tesztértéket tehet a felirat után; az érték nem valódi NAV-ellenőrző kód.

## Elfogadási tesztek

- Bekapcsolás után a zárt állapot menü jelenik meg, és a Napnyitás van kijelölve.
- Napnyitás kiválasztásakor a váltópénz-rögzítési kérdés jelenik meg, Igen/Nem válaszokkal.
- Igen esetén kategóriaválasztás, majd összegbevitel jelenik meg; a megadott érték jóváhagyható.
- Jóváhagyott összeg után az „újabb váltó?” kérdés jelenik meg; Igen ismételt beviteli ciklust, Nem lezárást eredményez.
- Sikeres lezáráskor a napnyitási bizonylat automatikusan előáll, a rögzített összegeket tartalmazza, majd a pénztárgép normál állapotba vált.
- A váltópénz regisztrálásának kihagyásakor a napnyitás sikeres; a nyugtán egyik valutához sem jelenik meg `KÉSZPÉNZ` sor.
- Ha csak az egyik valutához regisztráltak 0-nál nagyobb váltót, a nyugtán pontosan annak az egy valutának a `KÉSZPÉNZ` sora jelenik meg; a másik pénznem sora kimarad.
- A kategórialista csak HUF és EUR elemeket tartalmaz; alapértelmezésben HUF van kijelölve.
- A napnyitás során a „Regisztrál még váltót?” kérdésre tetszőleges számú alkalommal lehet Igen választ adni.
- HUF-számbevitelben decimális elválasztó nem fogadható el; EUR-nál a `,` gombbal tizedesvessző adható meg. Javítás egy utolsó számjegyet töröl, TÖRLÉS megszakít és a Zárt menübe visz.
- EUR-összeg kijelzésekor és nyomtatásakor vessző szerepel decimális elválasztóként.
- EUR-összeg bevitelekor a kezelő az egészrészt számjegyekkel, opcionális tizedesvesszővel, majd legfeljebb két tizedesjeggyel adhatja meg; a kijelzés és nyomtatás pontosan két tizedesjegyet használ.
- A HUF és EUR összeg felső határa 10 000 000 egység; a határérték elfogadott, az azt meghaladó érték nem, és az előírt Windows-hibaablak jelenik meg.
- A hibaablak pontosan tájékoztat a 10 000 000-es támogatási korlátról a „bocsika” szöveggel.
- A blokknyomtató UI-előnézete monospaced betűtípust használ; a megjelenített sorok legfeljebb 32 karakteresek, a hosszabb sorok tartalma tördelve teljes egészében olvasható.
- A napnyitás FORINT üzemmóddal indul akkor is, ha EUR váltópénzt is rögzítenek; EUR üzemmódra külön, manuálisan kell átváltani.
- HUF-bevitel csak számjegyeket fogad; EUR-bevitelben a számjegyek mellett az egészrész után a `,` tizedesvessző fogadható el, és legfeljebb két tizedesjegy írható be. Javítás minden aktiváláskor legfeljebb az utolsó beírt számjegyet törli.
- Az igen/nem kérdés alapértelmezett kijelölése Igen; a dialógusmodellben más alapértelmezett érték is beállítható.
- A bérleti határidő-üzenet nem jelenik meg.
- A napnyitási bizonylat nyomtatása mindig sikeresnek számít, és a mintán szereplő szövegezést használja.
- Sikeres napnyitás után pontosan egy nap `Open`; újabb napnyitás nem véglegesíthető, amíg ez nyitva van.
- TÖRLÉS-es megszakítás után nem marad aktív nap, és a félkész váltóösszegek nem jelennek meg a történeti napnyitásokban.
- Napzárás után, az aktuális process életciklusán belül a nap rekordja `Closed` állapotú és dátum szerint visszakereshető marad; a lezárási időpontja kitöltött.
- Két párhuzamos napnyitás véglegesítési kísérletéből legfeljebb az egyik hozhat létre aktív napot.
- A történeti nap bizonylata és nyitáskori pénztáros-/váltóadatai az aktuális processben későbbi napnyitás után is változatlanul visszaolvashatók.
