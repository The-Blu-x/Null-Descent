> **Język / Language:** [English (README.md)](README.md) | **Polski**

# Null-Descent
> Terminalowy roguelike czasu rzeczywistego pisany od zera w C# (.NET 10) bez zewnętrznych bibliotek.

![Status: Pre-Alpha / WIP](https://img.shields.io/badge/Status-Pre--Alpha-purple)
![Language: C#](https://img.shields.io/badge/Language-C%23_.NET_10-blue)
![Dependencies: Zero](https://img.shields.io/badge/Dependencies-Zero-green)

## O projekcie
**Null-Descent** to mroczny roguelike fantasy uruchamiany bezpośrednio w konsoli/terminalu, tworzony całkowicie w czystym C# bez zewnętrznych silników gier ani bibliotek. Osadzony w skażonych ruinach **Sektora Null**, łączy klasyczną estetykę ASCII z pętlą gry w czasie rzeczywistym (~60 FPS), mechaniką pola widzenia (FOV), 8-atrybutowym systemem rozwoju postaci, rozbudowaną matematyką walki, przełączaniem języka na żywo (`PL / EN`) oraz wbudowanym zestawem narzędzi deweloperskich i symulatorem starć.

---

## Najważniejsze funkcje
- **Silnik czasu rzeczywistego (~60 FPS):** Niezależne od liczby klatek timery ruchu i ataku (`deltaTime`), dynamicznie skalowane przez statystykę `Agility` każdej istoty.
- **Podwójnie buforowany renderer ASCII (`GameRenderer`):** Odświeżanie wyłącznie zmienionych komórek (zero migotania konsoli), podświetlenie ANSI pola przed graczem, boczny HUD w stylu mikro-terminala z paskami postępu (`HP`, `AT`, `XP`), telemetria na żywo (FPS, czas sesji, licznik zabójstw, wykryte istoty w FOV) oraz log walki.
- **Wycentrowane Menu Główne (`MainMenu`):** Responsywny układ dostosowujący się do rozmiaru okna terminala z opcjami `Nowa gra`, placeholderem `Kontynuuj`, przełącznikiem języka na żywo oraz `Zamknij grę`.
- **Dwujęzyczność na żywo (`Loc` — `PL / EN`):** Natychmiastowe przełączanie między polskim a angielskim w menu, HUD-zie, logach walki, interakcjach oraz nazwach istot z CSV (`Name` / `NameEn`).
- **8-atrybutowy rozwój postaci (`CharacterAttributes` i `CharacterMenu`):** Otwarta krzywa zdobywania poziomów (`XP`) przyznająca punkty cech do rozdania w `VIT`, `INT`, `END`, `STR`, `DEX`, `MAG`, `FTH` oraz `LCK` (`[C]`).
- **Bestiariusz Sektora Null na 100 pięter (`entities.csv`):** 10 przeciwników spójnych z fabułą książki podzielonych na 5 poziomów wyzwań (`T1·Słaby` do `T5·Boss`), zwieńczonych walką z finałowym bossem **Karą (Level 100)**.
- **Pole widzenia (FOV):** Algorytm rzucania promieni Bresenhama (`CastRay`) skalowany przez `Inteligencję` i blokowany przez ściany (`#`) oraz zamknięte drzwi (`+`).
- **Taktyczny system walki:** Rzuty `1k6` (pech `×0.75`, norma `×1.0`, krytyk `×1.5` modyfikowany przez `Szczęście`), testy trafienia i uniku oparte na zwinności, procentowa redukcja pancerza fizycznego oraz odporność na magię (bazowe 20% pancerza + bonusy runiczne i z `Wiary`).
- **4 tryby zachowań AI:** `Friendly` (NPC), `Neutral` (istoty neutralne), `PassiveAggressive` (neutralne do sprowokowania) oraz `Hostile` (wykrywanie, pościg i walka wręcz).
- **Szablony danych z plików CSV (`DataLoader`):** Istoty (`entities.csv`), przedmioty (`items.csv`) oraz kafelki mapy (`tiles.csv`) ładowane dynamicznie z plików zewnętrznych.
- **Wbudowane `DebugMenu` (`=`):** Edytor mapy na żywo (wstawianie/usuwanie istot, przedmiotów i kafelków kursorem), raporty stanu mapy oraz statystyczny symulator walk (pojedyncze starcia i masowe symulacje $N$ bitew).

---

## Sterowanie

| Klawisz | Akcja |
| :--- | :--- |
| `W` `A` `S` `D` | Ruch postaci lub atak wręcz po wejściu na wrogą istotę |
| `Strzałki` | Obrót kierunku patrzenia (`N`/`S`/`W`/`E`) bez ruchu |
| `E` | Interakcja z polem przed graczem (otwieranie/zamykanie drzwi) |
| `C` | Ekran atrybutów postaci (`VIT`, `INT`, `END`, `STR`, `DEX`, `MAG`, `FTH`, `LCK`) |
| `L` | Przełączenie języka gry na żywo (`PL` / `EN`) |
| `H` | Szybkie leczenie (`+15 HP`, skalowane przez `Wiarę`) |
| `P` | Włączenie/wyłączenie nakładki pola widzenia (`FOV`) |
| `=` | Otwarcie zapauzowanego Menu Deweloperskiego i Symulatora (`DebugMenu`) |
| `ESC` | Powrót do Menu Głównego / anulowanie akcji w podmenu |

---

## Status projektu i Roadmapa

### Co już działa:
<!-- WEB:DONE_START -->
- Pętla gry w czasie rzeczywistym (~60 FPS) z ruchem i czasem odnowienia ataku skalowanym zwinnością
- Podwójnie buforowany renderer ASCII z paskami HUD (HP, AT, XP), skanerem istot w FOV i logiem walki
- Wycentrowane Menu Główne z dynamicznym skalowaniem okna i przełączaniem języka PL/EN na żywo (Loc)
- Otwarty system poziomów XP oraz ekran rozwoju 8 atrybutów postaci ([C])
- Pole widzenia (FOV) oparte na raycastingu, skalowane Inteligencją i blokowane przez ściany oraz drzwi
- Kompletny system walki (rzuty 1k6, uniki ze zwinności, procentowy pancerz, odporność na magię, ataki wręcz/dystansowe/obszarowe)
- Cztery tryby zachowań AI (Friendly, Neutral, PassiveAggressive, Hostile)
- Parser plików CSV dla dwujęzycznych istot, przedmiotów i kafelków mapy
- 100-piętrowy bestiariusz Sektora Null w 5 poziomach wyzwań z bossem Karą na poziomie 100 (M05)
- Wbudowane DebugMenu (=) z edytorem mapy na żywo i masowym symulatorem bitew
<!-- WEB:DONE_END -->

### W trakcie prac (TODO):
<!-- WEB:TODO_START -->
- System 100 pięter ze schodami w dół i w górę (< / >) oraz odradzaniem przeciwników właściwych dla głębokości
- Proceduralny generator lochów (pokoje, korytarze, drzwi i wielopoziomowe układy)
- Pełne zarządzanie ekwipunkiem i przedmiotami (podnoszenie i zakładanie uzbrojenia w sloty postaci — M06)
- System zapisu i odczytu gry aktywujący opcję Kontynuuj w Menu Głównym
- Kompletna pętla rozgrywki z warunkiem zwycięstwa po pokonaniu Kary na 100. piętrze
<!-- WEB:TODO_END -->

---

## Uruchomienie

Wymagane środowisko: **.NET 10.0 SDK**.

```bash
git clone [https://github.com/The-Blu-x/Null-Descent.git](https://github.com/The-Blu-x/Null-Descent.git)
cd Null-Descent
dotnet run