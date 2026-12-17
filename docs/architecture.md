# Architecture

A tower defence game written in C# with the Avalonia framework. It follows the
MVVM pattern and uses Microsoft's CommunityToolkit.Mvvm to generate observable
properties and commands.

The code is based on SOLID principles, with a focus on reusability,
modularity and a data-driven architecture.

## Projects

- `TowerDefence.Models`: the Model of the MVVM architecture. It contains the
  game data (enemies, towers, map) and the game rules (movement, damage, gold).
  It knows nothing about the screen.
- `TowerDefence.ViewModels`: the ViewModel of the MVVM architecture. It links
  the View and the Model: it exposes the game data to the View, and contains
  the commands triggered by the player's actions.
- `TowerDefence.Views`: the View of the MVVM architecture. It contains the
  windows and controls written in AXAML, and the graphical assets. It displays
  the game and receives the player's input, but contains no game rules.
- `TowerDefence.Desktop`: the entry point. It creates and connects the other
  parts, then launches the game as a desktop app. Keeping it separate allows
  the other projects to be reused on another platform later.

## Folder structure

```
├── docs/                          Documentation and diagrams
├── src/
│   ├── TowerDefence.Desktop/      Entry point, game timer
│   ├── TowerDefence.Views/        Windows and controls
│   │   └── Assets/                Images
│   ├── TowerDefence.ViewModels/
│   └── TowerDefence.Models/
│       ├── Entities/              Enemies, towers, base
│       ├── Map/                   Tiles and path
│       ├── Definitions/           Stats of each tower, enemy and wave
│       ├── Targeting/             How a tower chooses its target
│       ├── Effects/               What an attack does
│       └── Data/                  Loading and saving
└── tests/
    └── TowerDefence.Models.Tests/
```

## Dependencies

[![Project dependencies](diagrams/dependencies.svg)](diagrams/dependencies.svg)

An arrow means "knows about". `Desktop` references all the other projects,
because it creates everything at startup.

`Models` does not know about the View or the ViewModel, so the game rules do
not depend on how the game is displayed. The interface can change without
touching the rules, and the rules can be tested without Avalonia.
