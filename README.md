# Tower Defence

A tower defence game in C# with Avalonia UI, made for the object-oriented programming course (ECAM, 2026).

Waves of enemies walk along a path towards your base. Build, upgrade and sell towers to stop them before your base is destroyed.

- **MVVM**: game rules in plain C# models, the views only display them
- **Data-driven**: towers, enemies, maps and waves live in JSON, no code to change
- **Test-driven**: models and view models written test first
- **Design patterns**: Strategy, Decorator, Observer, Factory, Type Object

## About

- **Author**: Guillaume Gillard
- **Course**: Object-Oriented Programming (PO3T), part of the teaching unit 3BEPO30 Software Engineering 1, ECAM Brussels, 2026
- **Teacher**: Quentin Lurkin, [course website](https://quentin.lurkin.xyz/courses/poo/)

## Report

The report for the course assessment is in [REPORT.md](REPORT.md).

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Linux or Windows

## Run the game

From the root of the repository:

```bash
make run
```

Without `make` (on Windows for instance):

```bash
dotnet run --project src/TowerDefence.Desktop
```

## Run the tests

```bash
make test
```

or `dotnet test`.

## Build a release

```bash
make publish
```

This builds self-contained Linux and Windows versions in `publish/`, with .NET included, so they run without installing anything.

## How to play

- **Build a tower**: click a tower kind in the shop (its price is shown), then click a green tile.
- **Select a tower**: click it to see its level, upgrade it, sell it for half of what it cost, or change its targeting (first, closest, weakest).
- **Freeze spell**: almost stops every enemy for 3 seconds, then needs 20 seconds to recharge.
- **Right click**: cancels the current selection.
- **Win** by clearing every wave, **lose** when your base reaches 0 health. At the end, type your name to save your score in the high scores.

| Tower      | Effect                                      |
| ---------- | ------------------------------------------- |
| archer     | single shot, hits ground and flying enemies |
| grenadier  | area damage, ground enemies only            |
| ice-wizard | slows enemies down                          |

| Enemy  | Particularity                                                     |
| ------ | ----------------------------------------------------------------- |
| runner | fast, slows and the freeze spell have their effect reduced by 50% |
| tank   | slow and tough, damage taken is reduced by 50%                    |
| flyer  | flies straight to the base, the grenadier cannot hit it           |

## Game data

The game content lives in `assets/data/`, outside the code:

- `enemies.json`: enemy kinds (speed, health, bounty, damage to the base, resistances)
- `towers.json`: tower kinds and their levels
- `maps.json`: maps as letter grids (`.` buildable, `#` path, `S` spawn, `B` base)
- `waves.json`: waves made of groups of enemies
- `levels.json`: each level picks a map and its waves, with starting gold and base health

New towers, enemies, maps or waves are added by editing these files, without changing the code.

High scores are saved in the user folder (`~/.config/TowerDefence` on Linux, `%AppData%\TowerDefence` on Windows).

## Project structure

| Project                   | Role                                               |
| ------------------------- | -------------------------------------------------- |
| `TowerDefence.Models`     | game rules, testable without Avalonia              |
| `TowerDefence.ViewModels` | turns the models into data for the screen (MVVM)   |
| `TowerDefence.Views`      | Avalonia views (XAML)                              |
| `TowerDefence.Desktop`    | starts the app, loads the data, runs the game loop |
| `tests/`                  | xUnit tests for the models and the view models     |
