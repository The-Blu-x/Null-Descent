# Null-Descent
> A zero-dependency, real-time terminal roguelike written from scratch in C# (.NET 10).

![Status: Pre-Alpha / WIP](https://img.shields.io/badge/Status-Pre--Alpha-purple)
![Language: C#](https://img.shields.io/badge/Language-C%23_.NET_10-blue)
![Dependencies: Zero](https://img.shields.io/badge/Dependencies-Zero-green)

## About the Project
**Null-Descent** is a dark fantasy roguelike running directly in a console/terminal, built entirely in pure C# without any third-party game engines or external libraries. It combines classic ASCII aesthetics with a real-time game loop (~60 FPS), line-of-sight mechanics (FOV), deep combat math, and an integrated in-game developer & simulation suite.

---

## Key Features
* **Real-Time Engine (~60 FPS):** Frame-independent movement and attack timers (`deltaTime`), dynamically scaled by each entity's `Agility` stat.
* **Double-Buffered ASCII Renderer (`GameRenderer`):** Cell-diff rendering (zero console flicker), ANSI facing highlight, micro-terminal side HUD with ASCII progress bars, live telemetry (FPS, session timer, kill counter, entities in FOV), and combat log.
* **Field of View (FOV):** Bresenham raycasting line-of-sight (`CastRay`) blocked by walls (`#`) and closed doors (`+`).
* **Tactical Combat System:** `1d6` damage rolls (fumble `×0.75`, normal `×1.0`, critical `×1.5`), agility-based hit/dodge checks, percentage physical armor reduction, and magic resistance (base 20% of armor + runic bonuses).
* **4 AI Behavior Modes:** `Friendly` (NPCs), `Neutral` (passive creatures), `PassiveAggressive` (neutral until provoked), and `Hostile` (player detection, pursuit, and melee combat).
* **CSV Data-Driven Templates (`DataLoader`):** Entities (`entities.csv`), items (`items.csv`), and map tiles (`tiles.csv`) loaded dynamically from external files.
* **Built-in `DebugMenu` (`=`):** Live map editor (place/delete entities, items, and tiles via targeting cursor), map state reports, and a statistical combat simulator (single duels and N-battle batch runs).

---

## Controls

| Key | Action |
| :--- | :--- |
| `W` `A` `S` `D` | Move character or bump into a hostile entity to perform a melee attack |
| `Arrow Keys` | Rotate facing direction (`N`/`S`/`W`/`E`) without moving |
| `E` | Interact with the tile in front of the player (open/close doors) |
| `H` | Quick heal (`+15 HP`) |
| `P` | Toggle Field of View (FOV) overlay on/off |
| `=` | Open paused Developer & Simulation Menu (`DebugMenu`) |
| `ESC` | Exit game / cancel menu action |

---

## Project Status & Roadmap

### Completed:
<!-- WEB:DONE_START -->
- Real-time game loop (~60 FPS) with agility-scaled movement and attack cooldowns
- Double-buffered ASCII renderer with micro-terminal HUD bars, FOV entity scanner, and combat log
- Raycast Field of View (FOV) with vision-blocking walls and doors
- Complete combat system (1d6 rolls, agility dodge, percentage armor, magic resist, melee/ranged/AoE attacks)
- Four AI behavior modes (Friendly, Neutral, PassiveAggressive, Hostile)
- CSV data loader for entities, items, and map tiles
- Built-in DebugMenu (=) with live targeting placement and N-battle combat simulator
<!-- WEB:DONE_END -->

### In Progress (TODO):
<!-- WEB:TODO_START -->
- Monster library across 5 challenge tiers (weak fodder to lethal boss) balanced via combat simulator (M05)
- Procedural dungeon generator (rooms, corridors, doors, and descending floors)
- Full inventory & equipment management (picking up and equipping items into character slots)
- Complete gameplay loop with win condition and final boss encounter
<!-- WEB:TODO_END -->

---

## Getting Started

Requires **.NET 10.0 SDK**.

```bash
git clone [https://github.com/The-Blu-x/Null-Descent.git](https://github.com/The-Blu-x/Null-Descent.git)
cd Null-Descent
dotnet run