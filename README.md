# Null-Descent
> Terminalowy roguelike czasu rzeczywistego pisany od zera w C# (.NET 10) bez zewnętrznych bibliotek.

![Status: Pre-Alpha / WIP](https://img.shields.io/badge/Status-Pre--Alpha-purple)
![Language: C#](https://img.shields.io/badge/Language-C%23_.NET_10-blue)
![Dependencies: Zero](https://img.shields.io/badge/Dependencies-Zero-green)

## O projekcie
**Null-Descent** to mroczny roguelike działający bezpośrednio w konsoli/terminalu, rozwijany bez zewnętrznych silników graficznych ani bibliotek firm trzecich. Łączy klasyczną estetykę ASCII z pętlą rozgrywki czasu rzeczywistego (~60 FPS), systemem pola widzenia (FOV), symulacją statystyk bojowych oraz rozbudowanym narzędziem deweloperskim wbudowanym bezpośrednio w grę.

---

## Najważniejsze cechy
* **Silnik czasu rzeczywistego (~60 FPS):** Niezależne timery ruchu i ataku (`deltaTime`), skalowane dynamicznie przez współczynnik zwinności (`Agility`) każdej istoty.
* **Podwójnie buforowany renderer ASCII (`GameRenderer`):** Odświeżanie wyłącznie zmienionych komórek ekranu (brak migotania konsoli), obsługa kolorów ANSI, boczny HUD z telemetrią (FPS, czas sesji, licznik zabójstw, status istot w polu widzenia) oraz log walki.
* **System pola widzenia (FOV):** Rzucanie promieni (algorytm Bresenhama) z obsługą przeszkód blokujących wzrok (ściany, zamknięte drzwi).
* **Zaawansowana mechanika walki:** Rzuty kością `1k6` (pech `×0.75`, standard `×1.0`, krytyk `×1.5`), szansa trafienia/uniku zależna od różnicy zwinności, procentowa redukcja pancerza fizycznego oraz odporność na magię (bazowe 20% pancerza + bonusy runiczne).
* **4 tryby zachowania AI:** `Friendly` (NPC), `Neutral` (zwierzęta), `PassiveAggressive` (neutralne do momentu sprowokowania) oraz `Hostile` (pościg za graczem i walka w zwarciu).
* **Dane napędzane plikami CSV (`DataLoader`):** Szablony istot (`entities.csv`), przedmiotów (`items.csv`) oraz kafelków mapy (`tiles.csv`) ładowane z zewnętrznych arkuszy.
* **Wbudowane `DebugMenu` (`=`):** Edytor mapy na żywo (stawianie/usuwanie istot, przedmiotów i ścian za pomocą kursora celowania), raporty stanu mapy oraz symulator pojedynków (pojedynczych i masowych po N walk).

---

## Sterowanie

| Klawisz | Akcja |
| :--- | :--- |
| `W` `A` `S` `D` | Ruch postaci oraz wejście w pole wroga (atak w zwarciu) |
| `Strzałki` | Obrót postaci / zmiana kierunku interakcji bez ruszania się z pola |
| `E` | Interakcja z otoczeniem przed postacią (otwieranie/zamykanie drzwi) |
| `H` | Szybkie leczenie postaci (`+15 HP`) |
| `P` | Włączenie / wyłączenie wizualizacji pola widzenia (FOV) |
| `=` | Otwarcie pauzowanego menu deweloperskiego (`DebugMenu`) |
| `ESC` | Wyjście z gry / anulowanie w menu |

---

## Status projektu i roadmapa

### Co już działa:
<!-- WEB:DONE_START -->
- Silnik rozgrywki czasu rzeczywistego (~60 FPS) z timerami ruchu i ataku skalowanymi zwinnością
- Podwójnie buforowany renderer ASCII z telemetrią FPS, HUD-em istot w zasięgu wzroku i logiem walki
- Pole widzenia (FOV) oparte na rzucaniu promieni z blokowaniem linii wzroku przez ściany i drzwi
- Pełny system walki (rzuty 1k6, uniki ze zwinności, pancerz procentowy, odporność na magię, ataki wręcz/dystansowe/obszarowe)
- Cztery tryby zachowań AI (Friendly, Neutral, PassiveAggressive, Hostile)
- Ładowanie szablonów istot, przedmiotów i kafelków z plików CSV
- Wbudowane DebugMenu (=) z trybem celowania na mapie oraz symulatorem tysięcy walk do balansu
<!-- WEB:DONE_END -->

### W trakcie prac (TODO):
<!-- WEB:TODO_START -->
- Proceduralny generator lochów (pokoje, korytarze i zejścia na kolejne poziomy)
- Pełny system ekwipunku (podnoszenie przedmiotów z ziemi i zakładanie ich do slotów postaci)
- Rozbudowa przedmiotów użytkowych i magicznych o unikalne efekty
- Kompletna pętla rozgrywki wraz z warunkiem zwycięstwa i walką z bossem
<!-- WEB:TODO_END -->

---

## Uruchomienie projektu

Wymagany zainstalowany **.NET 10.0 SDK**.

```bash
git clone [https://github.com/The-Blu-x/Null-Descent.git](https://github.com/The-Blu-x/Null-Descent.git)
cd Null-Descent
dotnet run