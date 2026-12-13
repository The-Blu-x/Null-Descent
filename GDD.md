# Null-Descent — Game Design Document (GDD)

---

### 1. Wizja i Tożsamość (Game Identity)
* **Jednozdaniowy Pitch:** Mroczny, terminalowy roguelike czasu rzeczywistego w czystym C#, łączący taktyczne pozycjonowanie ASCII z systemem magii, statystyk i proceduralną eksploracją głębin.
* **Filary rozgrywki (Design Pillars):**
  1. **Czytelność i surowość ASCII** — zero zewnętrznych silników, natychmiastowa reakcja terminala i przejrzysty HUD.
  2. **Taktyczny czas rzeczywisty** — płynna walka (~60 FPS), w której o przewadze decyduje zwinność, czas odnowienia ciosu i kontrola pola widzenia.
  3. **Głębia matematyczna i balans** — transparentne wzory walki weryfikowane symulatorem tysięcy starć.
* **Gatunek:** Real-Time Roguelike / Dungeon Crawler
* **Platforma docelowa:** PC (Konsola / Terminal — Linux, Windows, macOS)

---

### 2. Pętla Rozgrywki (Core Loop)
1. **Zwiad i kontrola widoczności:** Eksploracja nieznanych korytarzy z ograniczonym promieniem wzroku (`PlayerViewRadius = 5`) oraz otwieranie przejść (`E`).
2. **Starcie taktyczne:** Ocena zachowania napotkanej istoty, wykorzystanie wąskich przejść (np. drzwi) i wyprowadzanie ciosów z uwzględnieniem czasu odnowienia ataku.
3. **Zarządzanie zasobami i ekwipunkiem:** Leczenie ran (`H` / mikstury), zbieranie łupów i wzmacnianie pancerza, odporności na magię oraz broni.
4. **Zejście głębiej:** Przejście na kolejny, trudniejszy poziom lochu -> powrót do kroku 1 aż do konfrontacji ze strażnikiem artefaktu **Null**.

---

### 3. Mechaniki Świata i Eksploracji

#### 3.1. Siatka Mapy i Kafelki (`Map`, `Tile`, `WorldActions`)
* Świat składa się z dwuwymiarowej siatki kafelków o właściwościach: `IsWalkable` (przechodniość), `Interactable` (możliwość użycia klawiszem `E`) oraz `BlocksVision` (blokowanie linii wzroku).
* Mapy mogą być tworzone proceduralnie/kodowo (`BuildDefaultLayout`) lub wczytywane bezpośrednio z plików tekstowych (np. `#` ściana, `+` zamknięte drzwi, `-` otwarte drzwi, `.` podłoga).
* Postać posiada kierunek patrzenia (`facing`: `N`, `S`, `W`, `E`) aktualizowany ruchem (`WASD`) lub niezależnie samymi strzałkami, co pozwala np. otworzyć lub zamknąć drzwi bez wchodzenia w nie.

#### 3.2. Pole Widzenia (Field of View — FOV)
* Widoczność obliczana jest w każdej klatce za pomocą algorytmu **rzucania promieni Bresenhama (`CastRay`)** w promieniu kołowym wokół gracza.
* Ściany (`#`) oraz zamknięte drzwi (`+`) zatrzymują promień wzroku, uniemożliwiając podejrzenie przeciwników po drugiej stronie przegrody. Otwarcie drzwi (`-`) natychmiast odsłania dalszy korytarz.

#### 3.3. Zachowania Sztucznej Inteligencji (`EntityBehavior`)
Każda istota na mapie posiada jeden z czterech stanów behawioralnych:
* **`Friendly` (Przyjazny):** NPC (np. kupcy, mieszkańcy) — poruszają się powoli (`1.8×` bazowego czasu ruchu), a wejście na ich pole inicjuje dialog zamiast ataku.
* **`Neutral` (Neutralny):** Zwierzęta i istoty obojętne — swobodnie wędrują po planszy (`1.4×` czasu ruchu) i nie atakują gracza.
* **`PassiveAggressive` (Pasywno-agresywny):** Zachowują się jak istoty neutralne do momentu otrzymania pierwszego ciosu (nawet unikniętego) — natychmiast przechodzą w stan `Hostile`.
* **`Hostile` (Wrogi):** Wykrywają gracza w odległości Manhattan $\le 6$, dążą do skrócenia dystansu i wyprowadzają ataki w zwarciu, gdy znajdą się na sąsiednim polu (`manhattanDist == 1`).

---

### 4. System Walki i Czasu Rzeczywistego (`Entity`)

#### 4.1. Dynamika Czasu Rzeczywistego (~60 FPS)
Gra działa w pętli czasu rzeczywistego z krokiem `deltaTime`. Zarówno gracz, jak i istoty sterowane przez AI posiadają indywidualne liczniki odnowienia (`MoveTimer`, `AttackTimer`):
* **Gracz:** bazowy czas kroku `0.11 s`, bazowy czas odnowienia ataku `0.38 s`.
* **Istoty AI (skalowane przez `TotalAgility`, baza przy `10 AGI`):**
  $$\text{MoveCooldown} = \text{Clamp}\Big(0.55 - (\text{TotalAgility} - 10) \times 0.025,\; 0.22\text{ s},\; 1.10\text{ s}\Big)$$
  $$\text{AttackCooldown} = \text{Clamp}\Big(1.10 - (\text{TotalAgility} - 10) \times 0.035,\; 0.45\text{ s},\; 2.00\text{ s}\Big)$$
  *Po wyprowadzeniu ciosu przeciwnik otrzymuje krótki narzut opóźnienia ruchu ($0.5 \times \text{MoveCooldown}$), co pozwala graczowi taktycznie odskoczyć.*

#### 4.2. Cechy Bojowe i Ekwipunek (`Item`)
Postać posiada sloty na broń (`InvWeapon`) oraz pancerz (`InvHead`, `InvTorso`, `InvLegs`, `InvFeet`). Statystyki przedmiotów są parsowane z zapisu klucz-wartość (np. `ARM:10;MR:25;AGI:2`):
* **Zdrowie (`MaxHealth = DefaultHealth + BonusMaxHealth`):** Spadek `CurrentHealth` do `0` kończy rozgrywkę ekranem *Game Over* z opcją natychmiastowego restartu (`R`/`Enter`).
* **Siła Ataku (`TotalAttackPower`):** $\text{BaseDMG} + \text{WeaponDMG}$.
* **Zwinność (`TotalAgility`):** Wpływa na szybkość działania w czasie rzeczywistym oraz szansę trafienia i uniku.
* **Pancerz Fizyczny (`TotalArmor` — 0–100%):** Procentowa redukcja obrażeń fizycznych.
* **Odporność na Magię (`TotalMagicResist` — 0–100%):**
  $$\text{TotalMagicResist} = \min\Big(100\%,\; (\text{TotalArmor} \times 0.20) + \text{BonusMagicResist}\Big)$$

#### 4.3. Typy Ataków i Obrażeń
* **Zasięg / Obszar (`AttackType`):**
  * `Melee` (zwarcie, mnożnik $M_{\text{ataku}} = 1.0$)
  * `Ranged` (dystans w linii wzroku FOV, mnożnik $M_{\text{ataku}} = 0.85$)
  * `AreaOfEffect` (obszar o promieniu $R$, mnożnik $M_{\text{ataku}} = 0.70$, **omija uniki ze zwinności**)
* **Typ Obrażeń (`DamageType`):** `Physical` (redukowane przez `TotalArmor`) oraz `Magic` (redukowane przez `TotalMagicResist`).

#### 4.4. Algorytm Rozstrzygania Ciosu (`DealDamage`)
1. **Test trafienia / uniku** (dla ataków `Melee` i `Ranged`):
   $$\text{Szansa Trafienia} = \text{Clamp}\Big(75\% + (\text{Agility}_{\text{atakującego}} - \text{Agility}_{\text{celu}}) \times 4\%,\; 25\%,\; 95\%\Big)$$
2. **Rzut kością 1k6 (`1d6`):**
  * `1` — Pechowe trafienie ($M_{\text{kości}} = 0.75$)
  * `2–5` — Standardowe trafienie ($M_{\text{kości}} = 1.0$)
  * `6` — Trafienie krytyczne ($M_{\text{kości}} = 1.5$)
3. **Obrażenia końcowe:**
   $$\text{Obrażenia Surowe} = \text{TotalAttackPower} \times M_{\text{ataku}} \times M_{\text{kości}}$$
   $$\text{Obrażenia Końcowe} = \max\Big(1,\; \Big\lfloor \text{Obrażenia Surowe} \times \left(1 - \frac{\text{Redukcja \%}}{100}\right) \Big\rfloor\Big)$$
   *(Minimalnie `1` obrażeń przy trafieniu, o ile cel nie posiada pełnej niewrażliwości `100%`).*

---

### 5. Fabuła i Świat (Setting & Narrative)
* **Kontekst:** Starożytne, odcięte od reszty kontynentu podziemia **Sektora Null**, w których przepadli śmiałkowie poszukujący zakazanej mocy, bogactw i tytułowego artefaktu **Null**.
* **Cel gry (Win Condition):** Przetrwać zejście na najniższy poziom podziemi i pokonać strażnika artefaktu **Null**.

---

### 6. Oprawa Wizualna i Narzędzia Deweloperskie
* **Styl graficzny:** Terminal ASCII z podwójnym buforowaniem komórek (`GameRenderer`) i podświetleniem ANSI pola przed graczem.
* **Audio:** Brak (czysta ascetyka terminala).
* **Narzędzia diagnostyczne (`DebugMenu` + `CombatTester`):**
  * Wstawianie i usuwanie dowolnych istot, przedmiotów i kafelków z szablonów CSV na żywo.
  * Podgląd raportu wszystkich obiektów na mapie.
  * Symulator walk: test jednostkowy mechanik, raport pojedynczego pojedynku tura po turze oraz masowa symulacja statystyczna ($N$ walk z wyliczeniem procentu zwycięstw oraz min/śr./maks. liczby tur).

---

### 7. Zakres i Kamienie Milowe (Roadmap)

* [x] **M01 — Gra rozgrzewkowa:** Pierwszy prototyp poruszania się po siatce terminalowej, kolizji ze ścianami oraz przejście z walki przez wejście na dedykowaną interakcję klawiszem `E`[cite: 14, 23].
* [x] **M02 — Koncepcja i GDD:** Utworzenie repozytorium projektu, analiza cech roguelike oraz rozpoczęcie prac nad dokumentem projektowym (`GDD.md`)[cite: 24].
* [x] **M03 — Klasa `Map` i narzędzia edycji:**
    * Sprawdzanie możliwości umieszczenia oraz dodawanie/usuwanie istot i przedmiotów na planszy[cite: 19, 25].
    * Generowanie tekstowego raportu stanu mapy (`GenerateReport`)[cite: 19, 25].
    * Konstruowanie mapy z pliku tekstowego oraz budowa pustej/szablonowej planszy z manipulacją kafelkami (`WorldActions`)[cite: 11, 19, 25].
    * Wbudowany tryb testowy/edytor (`DebugMenu` pod `=`) oraz pole widzenia FOV (`CastRay`)[cite: 9, 19, 25].
* [x] **M04 — System walki i symulacje:**
    * Formalny opis cech bojowych (`HP`, `DMG`, `Armor`, `MagicResist`, `Agility`) i losowości (`1k6`) w `GDD.md`[cite: 14, 26].
    * Rozbudowa klasy `Entity` (leczenie, ranienie, test żywotności, rozstrzyganie ataków wręcz, dystansowych i obszarowych)[cite: 13, 26].
    * Testy jednostkowe, raporty pojedynczych pojedynków tura po turze oraz masowa symulacja $N$ walk w `CombatTester`[cite: 15, 26].
    * Przebudowa rozgrywki na pętlę czasu rzeczywistego (`~60 FPS`) z HUD-em w stylu mikro-terminala[cite: 8, 21].
* [ ] **M05 — Biblioteka potworów (5 poziomów wyzwań):**
    * Stworzenie minimum 5 poziomów wyzwań (Tier 1–5) w `entities.csv` wraz z opisami w `GDD.md`[cite: 22]:
        1. **Tier 1 (Słaby):** Nie stanowi zagrożenia solo dla początkującego bohatera, ale groźny w grupie[cite: 22].
        2. **Tier 2 (Umiarkowany):** Solo zazwyczaj przegrywa z początkującym graczem, lecz zadaje odczuwalne obrażenia[cite: 22].
        3. **Tier 3 (Równorzędny):** Szanse przeżycia w walce 1 na 1 z początkującym graczem na poziomie ~50%[cite: 22].
        4. **Tier 4 (Elitarny / Groźny):** Ogromne zagrożenie dla początkującego bohatera, do pokonania tylko przy dużym szczęściu i taktyce[cite: 22].
        5. **Tier 5 (Boss / Zabójczy):** Niemożliwy do pokonania na starcie, wymaga rozwoju postaci i ekwipunku[cite: 22].
    * Uwidocznienie poziomów wyzwań w raportach i symulatorze walk (`CombatTester` / `DebugMenu`)[cite: 22].
* [ ] **M06 — Proceduralny generator lochów i pełna pętla gry:** Generowanie wielopokojowych pięter, system zbierania ekwipunku z planszy oraz warunek zwycięstwa po pokonaniu Bossa.