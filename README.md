> **Language / Język:** **English** | [Polski (README.pl.md)](README.pl.md)
# Null-Descent
> A zero-dependency, real-time terminal roguelike written from scratch in C# (.NET 10).

![Status: Pre-Alpha / WIP](https://img.shields.io/badge/Status-Pre--Alpha-purple)
![Language: C#](https://img.shields.io/badge/Language-C%23_.NET_10-blue)
![Dependencies: Zero](https://img.shields.io/badge/Dependencies-Zero-green)

## About the Project
**Null-Descent** is a dark fantasy roguelike running directly in a console/terminal, built entirely in pure C# without any third-party game engines or external libraries. Set in the corrupted ruins of the **Null Sector**, it combines classic ASCII aesthetics with a real-time game loop (~60 FPS), line-of-sight mechanics (FOV), an 8-attribute RPG progression system, deep combat math, live bilingual support (`PL / EN`), and an integrated in-game developer & simulation suite.

---

## Key Features
- **Real-Time Engine (~60 FPS):** Frame-independent movement and attack timers (`deltaTime`), dynamically scaled by each entity's `Agility` stat.
- **Double-Buffered ASCII Renderer (`GameRenderer`):** Cell-diff rendering (zero console flicker), ANSI facing highlight, micro-terminal side HUD with ASCII progress bars (`HP`, `AT`, `XP`), live telemetry (FPS, session timer, kill counter, entities in FOV), and combat log.
- **Centered Main Menu (`MainMenu`):** Responsive terminal layout adapting to dynamic window dimensions with `New Game`, `Continue` placeholder, live language switcher, and `Exit`.
- **Live Bilingual Localization (`Loc` — `PL / EN`):** Instant switching between Polish and English across menus, HUD, combat logs, interactions, and CSV entity names (`Name` / `NameEn`).
- **8-Attribute RPG Progression (`CharacterAttributes` & `CharacterMenu`):** Open-ended XP leveling curve granting attribute points to allocate across `VIT`, `INT`, `END`, `STR`, `DEX`, `MAG`, `FTH`, and `LCK` (`[C]`).
- **100-Floor Null Sector Bestiary (`entities.csv`):** 10 lore-aligned enemies across 5 challenge tiers (`T1·Weak` to `T5·Boss`), culminating in the Level 100 final boss **Kara (Fallen Demigod)**.
- **Field of View (FOV):** Bresenham raycasting line-of-sight (`CastRay`) scaled by `Intelligence` and blocked by walls (`#`) and closed doors (`+`).
- **Tactical Combat System:** `1d6` damage rolls (fumble `×0.75`, normal `×1.0`, critical `×1.5` modified by `Luck`), agility-based hit/dodge checks, percentage physical armor reduction, and magic resistance (base 20% of armor + runic/faith bonuses).
- **4 AI Behavior Modes:** `Friendly` (NPCs), `Neutral` (passive creatures), `PassiveAggressive` (neutral until provoked), and `Hostile` (player detection, pursuit, and melee combat).
- **CSV Data-Driven Templates (`DataLoader`):** Entities (`entities.csv`), items (`items.csv`), and map tiles (`tiles.csv`) loaded dynamically from external files.
- **Built-in `DebugMenu` (`=`):** Live map editor (place/delete entities, items, and tiles via targeting cursor), map state reports, and a statistical combat simulator (single duels and N-battle batch runs).

---

## Controls

| Key | Action |
| :--- | :--- |
| `W` `A` `S` `D` | Move character or bump into a hostile entity to perform a melee attack |
| `Arrow Keys` | Rotate facing direction (`N`/`S`/`W`/`E`) without moving |
| `E` | Interact with the tile in front of the player (open/close doors) |
| `C` | Open Character Attributes screen (`VIT`, `INT`, `END`, `STR`, `DEX`, `MAG`, `FTH`, `LCK`) |
| `L` | Toggle game language live (`PL` / `EN`) |
| `H` | Quick heal (`+15 HP`, scaled by `Faith`) |
| `P` | Toggle Field of View (FOV) overlay on/off |
| `=` | Open paused Developer & Simulation Menu (`DebugMenu`) |
| `ESC` | Return to Main Menu / cancel menu action |

---

## Project Status & Roadmap

### Completed:
<!-- WEB:DONE_START -->
- Real-time game loop (~60 FPS) with agility-scaled movement and attack cooldowns
- Double-buffered ASCII renderer with micro-terminal HUD bars (HP, AT, XP), FOV entity scanner, and combat log
- Centered Main Menu with dynamic terminal resizing and live PL/EN language switching (Loc)
- Open-ended XP leveling system and 8-attribute character progression screen ([C])
- Raycast Field of View (FOV) scaled by Intelligence with vision-blocking walls and doors
- Complete combat system (1d6 rolls, agility dodge, percentage armor, magic resist, melee/ranged/AoE attacks)
- Four AI behavior modes (Friendly, Neutral, PassiveAggressive, Hostile)
- CSV data loader for bilingual entities, items, and map tiles
- 100-floor Null Sector monster library across 5 challenge tiers (M05)
- Built-in DebugMenu (=) with live targeting placement and N-battle combat simulator
<!-- WEB:DONE_END -->

### In Progress (TODO):
<!-- WEB:TODO_START -->
- 100-floor dungeon progression with ascending/descending staircases (< / >) and floor-based spawning
- Procedural dungeon generator (rooms, corridors, doors, and multi-floor layouts)
- Full inventory & equipment management (picking up and equipping items into character slots - M06)
- Save/load persistence system activating the Main Menu Continue option
- Complete gameplay loop with win condition and Level 100 Kara boss encounter
<!-- WEB:TODO_END -->

---

## Getting Started

Requires **.NET 10.0 SDK**.

```bash
git clone [https://github.com/The-Blu-x/Null-Descent.git](https://github.com/The-Blu-x/Null-Descent.git)
cd Null-Descent
dotnet run