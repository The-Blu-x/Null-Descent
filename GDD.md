## Null-Descent
___
#### 1. Wizja i Tożsamość (Game Identity)
- Jednozdaniowy Pitch (The Pitch): Roguelike w terminal z dodatkami magii.
- Mantra / Słowa-klucze (Design Pillars): [Maksymalnie 3 słowa określające emocje gracza lub styl, np. Szybkość, Chaotyczny humor, Precyzja].

#### 2. Podsumowanie (Summary)

- Gatunek (Genre): Roguelike
- Platformy docelowe (Platforms): PC

#### 3. Pętla Rozgrywki (Core Loop)
1. Eksploracja (szukanie przedmiotów w lochu)
2. Walka (pokonywanie przeciwników)
3. Rozwój (ulepszanie broni i ulepszanie postaci)
4. Zejscie niżej w odchłań (przejscie na kolejny level) -> Wróć do punktu pierwszego.

#### 4. Kluczowe Mechaniki (Key Features)

- Mechanika A: Przejscie na pole przeciwnika powoduje zadanie mu obrażeń i powrót na swoje pole.
- Mechanika B: Za pomocą klawisza **E** można wchodzić w interakcje z otoczeniem, przedmiotami lub NPC.

#### 4.1. System Walki (Combat System)

##### Cechy bojowe istot
* **Maksymalne Zdrowie (`MaxHealth`)**: Suma bazowego zdrowia (`DefaultHealth`, stałego dla gatunku/postaci) oraz modyfikatorów z ekwipunku (artefakty) i efektów (mikstury).
* **Aktualne Zdrowie (`CurrentHealth`)**: Bieżąca pula punktów życia. Spadek do `0` oznacza śmierć istoty (dla gracza wywołuje ekran *Game Over* z możliwością natychmiastowego restartu).
* **Obrażenia Bazowe (`BaseDMG`)**: Siła ataku bez broni (walka wręcz / pazury), wyrażona w postaci stałej wartości liczbowej.
* **Bonus Broni (`WeaponDMG`)**: Dodatkowe obrażenia zapewniane przez trzymany oręż lub rzucane zaklęcie.
* **Zwinność (`Agility`)**: Cecha określająca szybkość i refleks istoty. Wpływa bezpośrednio na szansę trafienia przeciwnika oraz uniknięcia jego ciosów (wysoka u zwinnych istot jak Gobliny, umiarkowana u Gracza, bardzo niska u ciężkich przeciwników jak Orki czy Trolle).
* **Pancerz (`Armor` — 0–100%)**: Procentowa redukcja obrażeń fizycznych. Teoretyczne maksimum wynosi `100` (całkowita odporność na obrażenia fizyczne). Przykładowo `20` pancerza redukuje `20%` otrzymywanych obrażeń fizycznych.
* **Odporność na Magię (`MagicResist` — 0–100%)**: Domyślnie wynosi **20% wartości pancerza fizycznego** ($0.2 \times \text{Armor}$), ale może być bezpośrednio zwiększana przez zaklęte lub pokryte runami elementy ekwipunku (`MR`).
* **Zasięg i Obszar (`AttackType`)**: Rozróżnienie między atakiem w zwarciu (`Melee` – zasięg 1, mnożnik `1.0`), dystansowym (`Ranged` – linia wzroku, zasięg $N$, mnożnik `0.85`) oraz obszarowym (`AreaOfEffect` – promień wokół punktu lub istoty, mnożnik `0.70`, omija uniki ze zwinności).
* **Typ Obrażeń (`DamageType`)**: Podział na obrażenia **Fizyczne (`Physical`)** oraz **Magiczne (`Magic`)**, niezależny od zasięgu ataku.

##### Mechanika trafień, losowości i wzór na obrażenia
1. **Test trafienia / uniku (Zwinność)**:
   Przed obliczeniem obrażeń dla ataków pojedynczych (`Melee`, `Ranged`) sprawdzana jest szansa na trafienie zależna od różnicy zwinności atakującego i celu:
   $$\text{Szansa Trafienia} = \text{Clamp}\Big(75\% + (\text{Agility}_{\text{atakującego}} - \text{Agility}_{\text{celu}}) \times 4\%,\; 25\%,\; 95\%\Big)$$
   *Ataki obszarowe (`AreaOfEffect`) trafiają wszystkie istoty w polu rażenia automatycznie.*

2. **Losowość obrażeń — rzut kością 1k6 (`1d6`)**:
   Po udanym trafieniu wykonywany jest rzut kością **1k6**:
  * **Wynik 1**: Pechowe trafienie (mnożnik $M_{\text{kości}} = 0.75$).
  * **Wynik 2–5**: Standardowe trafienie (mnożnik $M_{\text{kości}} = 1.0$).
  * **Wynik 6**: Trafienie krytyczne (mnożnik $M_{\text{kości}} = 1.5$).

3. **Uniwersalny wzór na obrażenia końcowe**:
   $$\text{Obrażenia Surowe} = (\text{BaseDMG} + \text{WeaponDMG}) \times M_{\text{ataku}} \times M_{\text{kości}}$$
   $$\text{Obrażenia Końcowe} = \Big\lfloor \text{Obrażenia Surowe} \times \left(1 - \frac{\text{Redukcja \%}}{100}\right) \Big\rfloor$$
   *Gdzie $\text{Redukcja \%}$ to $\min(100, \text{Armor})$ dla ataków fizycznych oraz $\min(100, 0.2 \cdot \text{Armor} + \text{Runy/Zaklęcia})$ dla ataków magicznych (minimalnie `1` punkt obrażeń przy trafieniu, o ile odporność nie wynosi `100%`).*

#### 5. Fabuła i Świat (Setting & Narrative)

- Kontekst: W starożytnych lochach **Sektoru Null** gdzie przepadło wielu osób poszukujących władzy, mocy, siły, bogactw, a także zaginionego artefaktu zwanego **Null**.
  Znalazłeś się ty, sam jeden, który w pojedynkę wybiera się w poszukiwanie tajemnic, w których poszukiwaniu jeszcze nikt nie wrocił żywy.
- Cel gry (Win Condition): Przejść na ostatni level lochu i zdobyć artefakt **Null,** który broniony jest przez bossa.

#### 6. Oprawa Wizualna i Audio (Art & Sound Direction)

- Styl graficzny (Art Style): Terminal, ASCII
- Referencje wizualne: Rogue
- Muzyka i dźwięk: Brak

#### 7. Sterowanie (Controls)

- Klawiatura / Mysz / Pad: WASD/Strzałki — ruch, Interakcja — E, Pole widzenia (FOV) — P, Menu budowania i symulator walk — `=`.

#### 8. Zakres i Plan (Scope & Roadmap)

- Co wyleci, jeśli braknie czasu (Nice-to-have):
  - System craftingu
  - . . .
- Kamienie milowe (Milestones):
  - [08.10.2026 / Tydzień  1:] Prototyp mechaniki ruchu.
  - [15.10.2026 / Tydzień  2:] Prototyp mechaniki walki.
  - [22.10.2026 / Tydzień  3:] Dodano wstępną implementację interakcji.
  - [29.10.2026 / Tydzień  4:] M01 (prosta gra na zajęciach) + Ulepszenie interakcji z "bumplogic" na klawisz **E**.
  - [05.11.2026 / Tydzień  5:] M02 Rozpoczęcie pracy nad GDD.
  - [12.11.2026 / Tydzień  6:] M03 Klasa Mapa (+ ewentualne klasy pomocnicze):
    - [x] sprawdzenie, czy umieszczenie przedmiotu w podanym miejscu jest możliwe
    - [x] sprawdzenie, czy umieszczenie istoty w podanym miejscu jest możliwe
    - [x] umieszczenie przedmiotu na podanym miejscu
    - [x] umieszczenie istoty na podanym miejscu
    - [x] usunięcie przedmiotu z podanego miejsca
    - [x] usunięcie istoty z podanego miejsca
    - [x] spis istot i przedmiotów na mapie (wraz z ich miejscami) — w postaci raportu tekstowego
    - [x] co najmniej jeden ze sposobów ręcznej konstrukcji/budowy nowego obiektu (ale najlepiej oba) z:
    - [x] wczytywanie (gorąco zalecane) — czyli konstruowanie nowego obiektu Mapy na podstawie opisu w pliku
    - [x] konstruowanie pustego (to jest złożonego z samych podłóg lub samych ścian) obiektu Mapy i metody do manipulowania nim — zamienianie rodzajów podanych pól na inne (czyli wstawianie przewidzianych elementów scenografii)
    - [x] prymitywne testowe wyświetlanie mapy wraz z odpowiednim (prostym!) interfejsem (umożliwiającym umieszczanie/przemieszczanie istot i przedmiotów na mapie oraz wypisywanie informacji o nich)
    - [x] prezentacja tych możliwości w testach
  - [19.11.2026 / Tydzień  7:] M03 Kontynuacja (Pole widzenia FOV, wczytywanie szablonów z CSV).
  - [26.11.2026 / Tydzień  8:] M04 Projekt i wstępna implementacja statystyk bojowych.
  - [03.12.2026 / Tydzień  9:] M04 System walki (końcowa implementacja):
    - [x] opis cech liczących się w walce oraz losowości (`1k6`, zwinność, pancerz procentowy, odporność na magię) w GDD
    - [x] rozwój klasy `Entity` (leczenie, ranienie, sprawdzanie HP i czy żyje, uniwersalna funkcja zadawania obrażeń, obsługa ataków wręcz, dystansowych i obszarowych)
    - [x] HUD z życiem i statystykami istot w polu widzenia po prawej stronie mapy oraz ekran Game Over z opcją restartu
    - [x] testy jednostkowe, raporty pojedynczych walk oraz symulator wielokrotnych walk (N powtórzeń) w menu debugowania
  - [10.12.2026 / Tydzień 10:] M05
  - [17.12.2026 / Tydzień 11:] M06