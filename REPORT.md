# Tower Defence: project report

|                 |                                                                                  |
| --------------- | -------------------------------------------------------------------------------- |
| **Student**     | Guillaume Gillard                                                                |
| **NOMA**        | `26225`                                                                          |
| **Course**      | Object-Oriented Programming (PO3T), teaching unit 3BEPO30 Software Engineering 1 |
| **Teacher**     | Quentin Lurkin                                                                   |
| **Institution** | ECAM Brussels Engineering School                                                 |
| **Date**        | 20 December 2026                                                                 |
| **Repository**  | https://github.com/gillard-guillaume/SW1-Tower-Defence-Project                   |

## Table of contents

- [Tower Defence: project report](#tower-defence-project-report)
  - [Table of contents](#table-of-contents)
  - [1. Introduction](#1-introduction)
  - [2. Extra feature: freeze spell](#2-extra-feature-freeze-spell)
  - [3. Architecture](#3-architecture)
  - [4. Class diagrams](#4-class-diagrams)
    - [4.1 Overview](#41-overview)
    - [4.2 Game](#42-game)
    - [4.3 Enemies and waves](#43-enemies-and-waves)
    - [4.4 Towers](#44-towers)
    - [4.5 Scores](#45-scores)
  - [5. Sequence diagram](#5-sequence-diagram)
  - [6. Activity diagram](#6-activity-diagram)
  - [7. Design patterns](#7-design-patterns)
    - [7.1 Strategy: tower targeting](#71-strategy-tower-targeting)
    - [7.2 Decorator: area damage](#72-decorator-area-damage)
    - [7.3 Factory: creating enemies and towers](#73-factory-creating-enemies-and-towers)
    - [7.4 Observer: updating the view](#74-observer-updating-the-view)
  - [8. SOLID principles](#8-solid-principles)
    - [8.1 Single Responsibility Principle (SRP)](#81-single-responsibility-principle-srp)
    - [8.2 Open/Closed Principle (OCP)](#82-openclosed-principle-ocp)
    - [8.3 Liskov Substitution Principle (LSP)](#83-liskov-substitution-principle-lsp)
    - [8.4 Interface Segregation Principle (ISP)](#84-interface-segregation-principle-isp)
    - [8.5 Dependency Inversion Principle (DIP)](#85-dependency-inversion-principle-dip)
  - [9. Extensibility](#9-extensibility)
    - [9.1 Adding a new enemy](#91-adding-a-new-enemy)
    - [9.2 Adding a new tower](#92-adding-a-new-tower)
    - [9.3 Adding a new attack effect](#93-adding-a-new-attack-effect)
  - [10. Conclusion](#10-conclusion)
  - [11. Sources and LLM acknowledgement](#11-sources-and-llm-acknowledgement)
    - [11.1 Sources](#111-sources)
    - [11.2 LLM acknowledgement](#112-llm-acknowledgement)

## 1. Introduction

This project is a tower defence game written in C# with Avalonia, for the Object-Oriented Programming course. The player builds, upgrades and sells towers on a map to stop waves of enemies before they reach the base.

The game follows the MVVM architecture and is data-driven: enemies, towers, maps, waves and levels are described in JSON files. The game logic was developed with test-driven development.

This report presents the extra feature, the architecture and the class, sequence and activity diagrams, then the design patterns and SOLID principles used, and how to extend the game with new content.

## 2. Extra feature: freeze spell

The player can cast a freeze spell with a button. All enemies on the map move at 10 % of their speed for 3 seconds, then the spell needs 20 seconds to recharge.

It is a separate class, `FreezeSpell`, owned by `GameModel`. It reuses the slow of the ice-wizard (`EnemyModel.SlowDown`), so the runner's slow resistance also works against it.

## 3. Architecture

![Project dependencies](docs/diagrams/architecture/dependencies.svg)

The solution is split into projects that follow MVVM. Each layer is isolated in its own project and only references the projects it needs, so the boundaries are checked by the compiler and not only by convention. For example, `Models` has no reference to Avalonia: game logic cannot use the interface by mistake, and it can be tested alone.

`Models` holds the game logic and depends on nothing. `ViewModels` exposes the models to the interface, and `Views` displays the ViewModels with Avalonia. `Desktop` starts the application, loads the JSON files and creates the objects.

Each arrow points to the project being used. No arrow goes back to `Views` or `Desktop`, so the game logic can be reused with another interface, for example a web version.

## 4. Class diagrams

Only the models are shown. The ViewModels and Views follow the MVVM pattern and only expose the models to the interface.

The PlantUML sources (`.puml`) are in [docs/diagrams](docs/diagrams).

### 4.1 Overview

![Package overview](docs/diagrams/class/overview.svg)

`Game` is the centre of the model and uses every other package. `Data` only builds the game from the JSON files, and `Enemies` is used by waves, towers and the spell.

### 4.2 Game

![Game package](docs/diagrams/class/game.svg)

`GameModel` owns the home base, the player and the freeze spell. `GameLoader` reads the level, the map and the other settings, then creates the game.

### 4.3 Enemies and waves

![Enemies and waves](docs/diagrams/class/enemies-waves.svg)

A wave asks `IEnemyFactory` for enemies by name (Factory). The factory finds their stats in `EnemyStats`, loaded from JSON (Type Object).

### 4.4 Towers

![Towers](docs/diagrams/class/towers.svg)

A tower receives its targeting strategy (Strategy) and its attack effect. `AreaEffect` implements `IAttackEffect` and wraps another effect (Decorator).

### 4.5 Scores

![Scores](docs/diagrams/class/scores.svg)

The game only knows `IHighScoreStore`. The file implementation is in the Desktop project (Dependency Inversion).

## 5. Sequence diagram

![Game tick](docs/diagrams/sequence/game-tick.svg)

This diagram shows one tick of the game loop. `GameTimer` calls `GameViewModel.Update` 60 times per second, and the ViewModel passes the elapsed time to `GameModel`.

The order of the steps matters. New enemies are added before moving, so they move in the same tick. Enemies move before towers shoot, so towers aim at their current positions. Enemies that reach the base are removed before towers shoot, so the player gets no bounty for them.

When the game is won or lost, `StateChanged` is raised and the tick stops, so nothing happens after the end of the game.

The frames follow the UML notation: `loop` repeats its content for each element, and `opt` runs it only when the condition in brackets is true.

## 6. Activity diagram

![Game flow](docs/diagrams/activity/game-flow.svg)

This diagram shows a game from the player's point of view, from loading the level to saving the score.

In the real game, the player clicks while the game runs: actions are handled between two ticks. The diagram puts them one after the other to keep the flow readable. A refused action, for example when the player does not have enough gold, does nothing and the game continues.

## 7. Design patterns

### 7.1 Strategy: tower targeting

**Problem:** A tower can choose its target in several ways (first enemy, closest, weakest), and the player can change it during the game. Putting all the cases in `TowerModel` with an `if`/`switch` would make the class grow with every new way of targeting.

**Solution:** Each way of choosing a target is its own class that implements `ITargetingStrategy`. The tower only keeps a reference to the interface and asks it for a target.

```csharp
public interface ITargetingStrategy
{
    string Name { get; }
    EnemyModel? SelectTarget(Position towerPosition, IReadOnlyList<EnemyModel> candidates);
}
```

**Why:** Adding a new targeting mode means adding one class, without touching `TowerModel`. Changing the mode during the game means swapping the object, and each strategy can be tested on its own.

### 7.2 Decorator: area damage

**Problem:** Some towers hit one enemy, others hit every enemy around the target. The area behaviour must work with any effect (damage or slow). Creating `AreaDamageEffect`, `AreaSlowEffect`, ... would duplicate the code for each combination.

**Solution:** `AreaEffect` implements `IAttackEffect` and wraps another `IAttackEffect`. It finds the enemies in the radius and applies the wrapped effect to each of them.

```csharp
public class AreaEffect(IAttackEffect innerEffect, double radius) : IAttackEffect
```

**Why:** The area is added only when `AreaRadius > 0` in `towers.json`. Any effect can become an area effect without writing a new class, and the tower does not know whether its effect is wrapped or not.

### 7.3 Factory: creating enemies and towers

**Problem:** Building an enemy or a tower takes several steps: finding its stats from its name, choosing the route (ground or flying), creating the targeting strategy and the attack effect. If `Wave` or `GameModel` did this themselves, they would depend on every concrete class and the creation code would be repeated.

**Solution:** The creation logic is grouped in two factories:

- `EnemyFactory` creates an enemy from its name, with its stats and its route.
- `TowerFactory` creates a tower with its targeting strategy and its attack effect, and creates the attack effect of each level (`CreateAttackEffect`).

`Wave` only asks for an enemy by name through the `IEnemyFactory` interface.

```csharp
public interface IEnemyFactory
{
    EnemyModel Create(string name);
}
```

**Why:** Creation lives in one place. `Wave` does not know how an enemy is built. The interface is mainly used in tests, but it also means `Wave` does not depend on a concrete factory. A new attack effect only needs one new line in `CreateAttackEffect`.

### 7.4 Observer: updating the view

**Problem:** The game model changes all the time (enemies move, gold changes, the game ends). The model must not know about the view, otherwise it could not be tested without Avalonia.

**Solution:** `GameModel` raises a `StateChanged` event when something important happens (game won or lost, score saved). `GameViewModel` subscribes to it. The ViewModels then notify the view through `INotifyPropertyChanged` (`ObservableObject`), and Avalonia updates the bindings.

```csharp
public event EventHandler<GameState>? StateChanged;
```

**Why:** The model only says that something changed, without knowing who is listening. The model can be tested alone, and the view can change without touching the game logic.

## 8. SOLID principles

### 8.1 Single Responsibility Principle (SRP)

**What:** a class should have only one responsibility, so only one reason to change.

**Where:** `HealthPoints` only manages health, `FreezeSpell` only manages the spell and its cooldown, `HighScoreTable` only keeps the top 10, and `GameLoader` only reads the JSON files.

**Why:** each small class can be tested alone, and a change in the score rules does not touch the game loop.

**Exception:** `GameModel` and `GameViewModel` still have several responsibilities. They could be split later (for example a tower manager and smaller ViewModels for the shop and the selected tower).

### 8.2 Open/Closed Principle (OCP)

**What:** code should be open to extension but closed to modification.

**Where:** a new targeting mode is a new class implementing `ITargetingStrategy`, and a new enemy or tower is a new entry in the JSON files.

**Why:** the game can be extended without changing code that already works and is already tested.

**Exception:** a new attack effect also needs one new line in the `switch` of `TowerFactory.CreateAttackEffect`, because the JSON gives the effect as a name. This is the only place to change. Robert C. Martin accepts this in _Clean Code_: a single `switch`, hidden in a factory, that creates polymorphic objects.

### 8.3 Liskov Substitution Principle (LSP)

**What:** any implementation of an interface can replace another without breaking the code that uses it.

**Where:** every `IAttackEffect` (`DamageEffect`, `SlowEffect`, `AreaEffect`) and every `ITargetingStrategy` can be used in place of another.

**Why:** `TowerModel` works the same whatever effect or strategy it receives. This is what makes the Decorator possible: `AreaEffect` is used exactly like the effect it wraps.

### 8.4 Interface Segregation Principle (ISP)

**What:** many small interfaces are better than one big one, so a class never depends on methods it does not use.

**Where:** the interfaces are small and have one purpose: `ITargetingStrategy` chooses a target, `IAttackEffect` applies an effect, and `IHighScoreStore` saves and loads scores.

**Why:** a class only implements what it needs. A new effect does not have to know anything about the targeting strategy.

### 8.5 Dependency Inversion Principle (DIP)

**What:** code should depend on abstractions, not on concrete classes.

**Where:** `GameViewModel` depends on `IHighScoreStore`, not on `JsonFileHighScoreStore`. The real implementation, which writes to a file, is created in the Desktop project and given to the ViewModel.

**Why:** the ViewModels do not depend on the file system, so the tests use `SampleHighScoreStore` instead of a real file. The same idea applies to `Wave` and `IEnemyFactory`.

**Exception:** `GameModel` calls the static `TowerFactory` directly. It has no interface because no test needs a fake tower factory: it only builds objects and has no side effect.

## 9. Extensibility

Enemy and tower kinds are data, not classes ([Type Object](https://gameprogrammingpatterns.com/type-object.html) pattern, Robert Nystrom). `EnemyStats` and `TowerStats` are loaded from JSON files in `assets/data/`, so most additions need no code.

### 9.1 Adding a new enemy

Add an entry in `enemies.json`:

```json
{
  "name": "armoured-runner",
  "speed": 2.0,
  "maxHealth": 80,
  "bounty": 15,
  "damageToBase": 1,
  "isFlying": false,
  "damageResistance": 0.3,
  "slowResistance": 0.5
}
```

Then use its name in a wave of `waves.json`. `EnemyFactory` finds it by name.

### 9.2 Adding a new tower

Add an entry in `towers.json`, with an existing effect and one object per level:

```json
{
  "name": "sniper",
  "canTargetFlyingEnemies": true,
  "attackEffect": "damage",
  "levels": [
    { "cost": 80, "range": 6, "fireRate": 0.5, "damage": 40 },
    { "cost": 60, "range": 7, "fireRate": 0.6, "damage": 60 }
  ]
}
```

The tower appears in the shop automatically, because the shop is built from the loaded `TowerStats`.

### 9.3 Adding a new attack effect

A new behaviour (for example poison) needs code:

1. Create a class implementing `IAttackEffect`.
2. Add one line in the `switch` of `TowerFactory.CreateAttackEffect`.

The area version comes for free: setting `areaRadius` in the JSON wraps the effect in an `AreaEffect`.

## 10. Conclusion

The game meets the requirements: towers can be built, upgraded and sold, three tower types and three enemy types with different behaviours, waves and levels configured in JSON, win and loss conditions, high scores, and a freeze spell as an extra feature.

Three choices shaped the project:

- **Composition over inheritance.** The first version used inheritance (a `GameEntity` base class for enemies and towers). It forced the class hierarchy to be decided early, before knowing how enemies and towers would evolve, and every new idea had to fit into it. Refactoring to composition (strategies and effects given to the tower) made the code much simpler and easier to extend.
- **Data-driven design.** Enemies, towers, maps, waves and levels are described in JSON, so new content needs no code.
- **Test-driven development.** Writing the tests first kept the game logic reliable as it grew, and made the refactoring to composition safe. All 102 tests pass (`make test`), across the Models and ViewModels projects.

Thanks to MVVM, the game logic does not depend on the view. The interface could therefore be improved with graphic assets (sprites, animations) without touching the models. A web version is also possible, because Avalonia can run in a browser.

Other possible improvements: splitting `GameModel` and `GameViewModel` (see SRP), and adding more levels and maps.

## 11. Sources and LLM acknowledgement

### 11.1 Sources

- [Course slides](https://quentin.lurkin.xyz/courses/poo/slides/), PO3T (Quentin Lurkin, ECAM Brussels)
- Robert Nystrom, [Game Programming Patterns](https://gameprogrammingpatterns.com/): game architecture and patterns.
- Robert C. Martin, _Clean Code_: SOLID principles and the use of a single `switch` in a factory.
- [.NET documentation](https://learn.microsoft.com/dotnet/) and [C# coding conventions](https://learn.microsoft.com/dotnet/csharp/fundamentals/coding-style/coding-conventions) (Microsoft Learn).
- [Avalonia documentation](https://docs.avaloniaui.net/) and [CommunityToolkit.Mvvm documentation](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/).
- [PlantUML documentation](https://plantuml.com/) for the diagrams.
- [Stack Overflow](https://stackoverflow.com/) for C# and Avalonia questions, and for discussions on architecture and design choices.

### 11.2 LLM acknowledgement

A first version of the project was written without LLMs. LLMs were then used throughout the rest of the project to speed up development: to review the architecture, to challenge the design ideas by discussing alternatives, to explain C#, Avalonia and MVVM concepts, and to review this report. In the TDD cycle, LLMs proposed the failing tests, and the code was then written and adapted to make them pass.
