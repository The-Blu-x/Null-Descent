# Null-Descent — Game Design Document (GDD)

---

### 1. Wizja i Tożsamość (Game Identity)
- **Jednozdaniowy Pitch:** Mroczny, terminalowy roguelike czasu rzeczywistego w czystym C#, łączący taktyczne pozycjonowanie ASCII z systemem magii, rozwojem 8 atrybutów i eksploracją 100 pięter ruin Sektora Null.
- **Filary rozgrywki (Design Pillars):**
    1. **Czytelność i surowość ASCII** — zero zewnętrznych silników, natychmiastowa reakcja terminala, wycentrowane menu główne i przejrzysty HUD.
    2. **Taktyczny czas rzeczywisty** — płynna walka (~60 FPS), w której o przewadze decyduje zwinność, czas odnowienia ciosu i kontrola pola widzenia.
    3. **Głębia matematyczna i balans** — transparentne wzory walki i progresji weryfikowane symulatorem tysięcy starć.
- **Gatunek:** Real-Time Roguelike / Dungeon Crawler
- **Platforma docelowa:** PC (Konsola / Terminal — Linux, Windows, macOS)
- **Wsparcie językowe:** Pełna dwujęzyczność na żywo (`Polski` / `English`, przełączana klawiszem `L`).

---

### 2. Pętla Rozgrywki (Core Loop)
1. **Zwiad i kontrola widoczności:** Eksploracja nieznanych korytarzy z promieniem wzroku (`PlayerViewRadius = 5 + bonus z INT`) oraz otwieranie przejść (`E`).
2. **Starcie taktyczne:** Ocena poziomu zagrożenia napotkanej istoty (`Tier 1–5`), wykorzystanie wąskich przejść (np. drzwi) i wyprowadzanie ciosów z uwzględnieniem czasu odnowienia ataku.
3. **Rozwój postaci i zarządzanie zasobami:** Zdobywanie doświadczenia (`XP`), rozdzielanie punktów na 8 atrybutów (`C`), leczenie ran (`H` / mikstury) oraz wzmacnianie ekwipunku.
4. **Zejście przez 100 pięter:** Przechodzenie schodami (`>` / `<`) na kolejne kondygnacje Sektora Null -> powrót do kroku 1 aż do finałowego starcia z **Karą (Level 100)** na najniższym piętrze.

---

### 3. Mechaniki Świata i Eksploracji

#### 3.1. Siatka Mapy i Kafelki (`Map`, `Tile`, `WorldActions`)
- Świat składa się z dwuwymiarowej siatki kafelków o właściwościach: `IsWalkable` (przechodniość), `Interactable` (możliwość użycia klawiszem `E`) oraz `BlocksVision` (blokowanie linii wzroku).
- Mapy mogą być tworzone proceduralnie/kodowo (`BuildDefaultLayout`) lub wczytywane bezpośrednio z plików zewnętrznych (np. `#` ściana, `+` zamknięte drzwi, `-` otwarte drzwi, `.` podłoga, `>` zejście w dół, `<` wejście w górę).
- Postać posiada kierunek patrzenia (`facing`: `N`, `S`, `W`, `E`) aktualizowany ruchem (`WASD`) lub niezależnie samymi strzałkami, co pozwala otworzyć lub zamknąć drzwi bez wchodzenia w nie.

#### 3.2. Pole Widzenia (Field of View — FOV)
- Widoczność obliczana jest w każdej klatce za pomocą algorytmu **rzucania promieni Bresenhama (`CastRay`)** w promieniu kołowym wokół gracza, skalowanym przez atrybut **Inteligencji (`INT`)**.
- Ściany (`#`) oraz zamknięte drzwi (`+`) zatrzymują promień wzroku, uniemożliwiając podejrzenie przeciwników po drugiej stronie przegrody. Otwarcie drzwi (`-`) natychmiast odsłania dalszy korytarz.

#### 3.3. Zachowania Sztucznej Inteligencji (`EntityBehavior`)
Każda istota na mapie posiada jeden z czterech stanów behawioralnych:
- **`Friendly` (Przyjazny):** NPC (np. kupcy, mieszkańcy) — poruszają się powoli (`1.8×` bazowego czasu ruchu), a wejście na ich pole inicjuje dialog zamiast ataku.
- **`Neutral` (Neutralny):** Zwierzęta i istoty obojętne — swobodnie wędrują po planszy (`1.4×` czasu ruchu) i nie atakują gracza.
- **`PassiveAggressive` (Pasywno-agresywny):** Zachowują się jak istoty neutralne do momentu otrzymania pierwszego ciosu (nawet unikniętego) — natychmiast przechodzą w stan `Hostile`.
- **`Hostile` (Wrogi):** Wykrywają gracza w odległości Manhattan $\le 6$, dążą do skrócenia dystansu i wyprowadzają ataki w zwarciu, gdy znajdą się na sąsiednim polu (`manhattanDist == 1`).

---

### 4. System Walki, Rozwoju i Czasu Rzeczywistego (`Entity`, `CharacterAttributes`)

#### 4.1. Dynamika Czasu Rzeczywistego (~60 FPS)
Gra działa w pętli czasu rzeczywistego z krokiem `deltaTime`. Zarówno gracz, jak i istoty sterowane przez AI posiadają indywidualne liczniki odnowienia (`MoveTimer`, `AttackTimer`):
- **Gracz:** bazowy czas kroku `0.11 s`, bazowy czas odnowienia ataku `0.38 s`.
- **Istoty AI (skalowane przez `TotalAgility`, baza przy `10 AGI`):**
  $$\text{MoveCooldown} = \text{Clamp}\Big(0.55 - (\text{TotalAgility} - 10) \times 0.025,\; 0.22\text{ s},\; 1.10\text{ s}\Big)$$
  $$\text{AttackCooldown} = \text{Clamp}\Big(1.10 - (\text{TotalAgility} - 10) \times 0.035,\; 0.45\text{ s},\; 2.00\text{ s}\Big)$$
  *Po wyprowadzeniu ciosu przeciwnik otrzymuje krótki narzut opóźnienia ruchu ($0.5 \times \text{MoveCooldown}$), co pozwala graczowi taktycznie odskoczyć.*

#### 4.2. Progresja Poziomów (`XP`) i 8 Atrybutów Postaci (`[C]`)
Gra posiada otwartą krzywą doświadczenia bez twardego limitu poziomu. Próg awansu wynosi:
$$\text{XpToNextLevel} = 50 + 25 \times \text{Level}^2$$
Każdy awans w pełni regeneruje zdrowie (`CurrentHealth = MaxHealth`) oraz przyznaje **2 punkty cech** do rozdania w ekranie postaci (`CharacterMenu` pod klawiszem `C`). Bazowa wartość każdej cechy wynosi `10`:

| Atrybut | Skrót | Działanie mechaniczne |
| :--- | :---: | :--- |
| **Żywotność** (*Vitality*) | `VIT` | `+4` do maksymalnego zdrowia (`MaxHealth`) za każdy punkt |
| **Inteligencja** (*Intelligence*) | `INT` | `+1` kratka do promienia pola widzenia (`FOV`) co `3` punkty |
| **Wytrzymałość** (*Endurance*) | `END` | `+1%` do bazowego pancerza fizycznego co `2` punkty |
| **Siła** (*Strength*) | `STR` | `+0.5` do fizycznej siły ataku (`TotalAttackPower`) za każdy punkt |
| **Zręczność** (*Dexterity*) | `DEX` | `+1` do zwinności (`TotalAgility`) za każdy punkt (trafienie, unik, cooldowny) |
| **Magia** (*Magic*) | `MAG` | `+1.0` do mocy ataków magicznych (`TotalMagicPower`) za każdy punkt |
| **Wiara** (*Faith*) | `FTH` | `+2%` odporności na magię (`MagicResist`) oraz `+5%` skuteczności leczenia za punkt |
| **Szczęście** (*Luck*) | `LCK` | `+2%` szansy na krytyczny rzut `6` na kości `1k6` oraz łagodzenie pechowych rzutów `1` |

#### 4.3. Cechy Bojowe i Ekwipunek (`Item`)
Postać posiada sloty na broń (`InvWeapon`) oraz pancerz (`InvHead`, `InvTorso`, `InvLegs`, `InvFeet`). Statystyki przedmiotów są parsowane z zapisu klucz-wartość (np. `ARM:10;MR:25;AGI:2`):
- **Zdrowie (`MaxHealth = DefaultHealth + HealthBonus(VIT) + BonusMaxHealth`):** Spadek `CurrentHealth` do `0` kończy rozgrywkę ekranem *Game Over* z opcją natychmiastowego restartu (`R`/`Enter`).
- **Siła Ataku Fizycznego (`TotalAttackPower`):** $\text{BaseDMG} + \text{StrengthBonus} + \text{WeaponDMG}$.
- **Moc Magiczna (`TotalMagicPower`):** $\text{BaseDMG} + \text{MagicBonus} + \text{WeaponDMG}$.
- **Zwinność (`TotalAgility`):** Wpływa na szybkość działania w czasie rzeczywistym oraz szansę trafienia i uniku.
- **Pancerz Fizyczny (`TotalArmor` — 0–100%):** Procentowa redukcja obrażeń fizycznych.
- **Odporność na Magię (`TotalMagicResist` — 0–100%):**
  $$\text{TotalMagicResist} = \min\Big(100\%,\; (\text{TotalArmor} \times 0.20) + \text{BonusMagicResist}\Big)$$

#### 4.4. Typy Ataków i Obrażeń
- **Zasięg / Obszar (`AttackType`):**
    - `Melee` (zwarcie, mnożnik $M_{\text{ataku}} = 1.0$)
    - `Ranged` (dystans w linii wzroku FOV, mnożnik $M_{\text{ataku}} = 0.85$)
    - `AreaOfEffect` (obszar o promieniu $R$, mnożnik $M_{\text{ataku}} = 0.70$, **omija uniki ze zwinności**)
- **Typ Obrażeń (`DamageType`):** `Physical` (redukowane przez `TotalArmor`) oraz `Magic` (redukowane przez `TotalMagicResist`).

#### 4.5. Algorytm Rozstrzygania Ciosu (`DealDamage`)
1. **Test trafienia / uniku** (dla ataków `Melee` i `Ranged`):
   $$\text{Szansa Trafienia} = \text{Clamp}\Big(75\% + (\text{Agility}_{\text{atakującego}} - \text{Agility}_{\text{celu}}) \times 4\%,\; 25\%,\; 95\%\Big)$$
2. **Rzut kością 1k6 (`1d6`, modyfikowany atrybutem `Luck`):**
    - `1` — Pechowe trafienie ($M_{\text{kości}} = 0.75$)
    - `2–5` — Standardowe trafienie ($M_{\text{kości}} = 1.0$)
    - `6` — Trafienie krytyczne ($M_{\text{kości}} = 1.5$)
3. **Obrażenia końcowe:**
   $$\text{Obrażenia Surowe} = \text{MocBazowa} \times M_{\text{ataku}} \times M_{\text{kości}}$$
   $$\text{Obrażenia Końcowe} = \max\Big(1,\; \Big\lfloor \text{Obrażenia Surowe} \times \left(1 - \frac{\text{Redukcja \%}}{100}\right) \Big\rfloor\Big)$$
   *(Minimalnie `1` obrażeń przy trafieniu, o ile cel nie posiada pełnej niewrażliwości `100%`).*

---

### 5. Fabuła, Świat i Bestiariusz Sektora Null (Setting & Bestiary)
- **Kontekst:** **Sektor Null** to centralna, skażona mroczną magią część kontynentu — pozostałość po wysoko rozwiniętej cywilizacji, która upadła tysiące lat temu w wyniku katastrofy wywołanej przez uwolnioną spod kontroli półboginię **Karę**.
- **Cel gry (Win Condition):** Przetrwać zejście przez **100 pięter** ruin i laboratoriów oraz pokonać finałowego bossa — **Karę (Level 100)** na najniższym poziomie.
- **Bestiariusz Sektora Null (5 Poziomów Wyzwań — `entities.csv`):**
    1. **Tier 1 (`T1·Słaby` — piętra 1–30):** *Goblin Padlinożerca* (`g`, Lv. 1), *Czarny Szkielet* (`s`, Lv. 5 — kości przesiąknięte smolistą magią Null).
    2. **Tier 2 (`T2·Zwykły` — piętra 15–50):** *Ork z Rubieży* (`O`, Lv. 15), *Zniekształcony Badacz* (`h`, Lv. 22 — zmutowani uczeni dawnego królestwa).
    3. **Tier 3 (`T3·Równy` — piętra 35–75):** *Mroczna Zbroja* (`A`, Lv. 35 — pusty pancerz ożywiony magią), *Chimera Eksperymentalna* (`C`, Lv. 48).
    4. **Tier 4 (`T4·Elita` — piętra 60–99):** *Mroczny Rycerz* (`K`, Lv. 65 — ożywione zwłoki elitarnych wojowników królestwa), *Runiczny Konstrukt* (`G`, Lv. 78).
    5. **Tier 5 (`T5·Boss` — piętra 85–100):** *Pradawny Smok Otchłani* (`D`, Lv. 90 — zdolny przybierać ludzką postać), **Kara — Upadła Półbogini** (`Q`, Lv. 100, piętro 100).

---

### 6. Oprawa Wizualna i Narzędzia Deweloperskie
- **Styl graficzny:** Terminal ASCII z podwójnym buforowaniem komórek (`GameRenderer`), podświetleniem ANSI pola przed graczem oraz wycentrowanym ekranem startowym (`MainMenu`).
- **Audio:** Brak (czysta ascetyka terminala).
- **Narzędzia diagnostyczne (`DebugMenu` + `CombatTester`):**
    - Wstawianie i usuwanie dowolnych istot, przedmiotów i kafelków z szablonów CSV na żywo.
    - Podgląd raportu wszystkich obiektów na mapie.
    - Symulator walk: test jednostkowy mechanik, raport pojedynczego pojedynku tura po turze oraz masowa symulacja statystyczna ($N$ walk z wyliczeniem procentu zwycięstw oraz min/śr./maks. liczby tur).

---

### 7. Zakres i Kamienie Milowe (Roadmap)

- [x] **M01 — Gra rozgrzewkowa:** Pierwszy prototyp poruszania się po siatce terminalowej, kolizji ze ścianami oraz przejście z walki przez wejście na dedykowaną interakcję klawiszem `E`.
- [x] **M02 — Koncepcja i GDD:** Utworzenie repozytorium projektu, analiza cech roguelike oraz rozpoczęcie prac nad dokumentem projektowym (`GDD.md`).
- [x] **M03 — Klasa `Map` i narzędzia edycji:**
    - Sprawdzanie możliwości umieszczenia oraz dodawanie/usuwanie istot i przedmiotów na planszy.
    - Generowanie tekstowego raportu stanu mapy (`GenerateReport`).
    - Konstruowanie mapy z pliku tekstowego oraz budowa pustej/szablonowej planszy z manipulacją kafelkami (`WorldActions`).
    - Wbudowany tryb testowy/edytor (`DebugMenu` pod `=`) oraz pole widzenia FOV (`CastRay`).
- [x] **M04 — System walki i symulacje:**
    - Formalny opis cech bojowych (`HP`, `DMG`, `Armor`, `MagicResist`, `Agility`) i losowości (`1k6`) w `GDD.md`.
    - Rozbudowa klasy `Entity` (leczenie, ranienie, test żywotności, rozstrzyganie ataków wręcz, dystansowych i obszarowych).
    - Testy jednostkowe, raporty pojedynczych pojedynków tura po turze oraz masowa symulacja $N$ walk w `CombatTester`.
    - Przebudowa rozgrywki na pętlę czasu rzeczywistego (`~60 FPS`) z HUD-em w stylu mikro-terminala.
- [x] **M05 — Biblioteka potworów (5 poziomów wyzwań), rozwój postaci i lokalizacja:**
    - Stworzenie 10 przeciwników Sektora Null w 5 poziomach wyzwań (Tier 1–5) w `entities.csv` rozłożonych na 100 pięter (w tym boss **Kara** na poziomie 100).
    - Wdrożenie otwartej krzywej `XP`, 8 atrybutów postaci oraz menu rozwoju pod klawiszem `C` (`CharacterMenu`).
    - Dodanie wycentrowanego menu głównego (`MainMenu`) oraz przełączania języka na żywo (`PL / EN` w `Loc.cs`).
    - Uwidocznienie poziomów wyzwań w HUD-zie, raportach i symulatorze walk (`CombatTester` / `DebugMenu`).
- [ ] **M06 — Proceduralny generator 100 pięter, ekwipunek i pełna pętla gry:** Generowanie wielopokojowych pięter ze schodami (`>` / `<`), respawnowanie przeciwników właściwych dla głębokości, system zbierania i zakładania ekwipunku (`items.csv`, `[I]`) oraz warunek zwycięstwa po pokonaniu Kary na 100. piętrze.