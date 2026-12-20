using TowerDefence.Models.Data;
using TowerDefence.Models.Map;
using TowerDefence.Models.Scores;
using TowerDefence.ViewModels.Enemies;
using TowerDefence.ViewModels.Game;
using TowerDefence.ViewModels.Map;
using TowerDefence.ViewModels.Tests.Helpers;

namespace TowerDefence.ViewModels.Tests.Game;

public class GameViewModelTests
{
    [Fact]
    public void Tiles_FourByThreeMap_HasOneTilePerSquare()
    {
        // Arrange: 4 columns, 3 rows, base in the bottom right corner
        var map = MapLoader.Parse(
            """
            S#..
            .#..
            .##B
            """
        );

        // Act
        var viewModel = new GameViewModel(
            SampleGames.Create(),
            map,
            towerKinds: [],
            highScoreStore: new SampleHighScoreStore(),
            tileSize: 32
        );

        // Assert: 12 tiles, and the base tile is at its place in pixels
        Assert.Equal(12, viewModel.Tiles.Count);
        Assert.Contains(viewModel.Tiles, tile =>
            (tile.X == 96) && (tile.Y == 64) && (tile.Type == TileType.HomeBase)
        );
    }

    [Fact]
    public void BoardSize_FourByThreeMap_IsConvertedToPixels()
    {
        // Arrange: 4 columns, 3 rows
        var map = MapLoader.Parse(
            """
            S#..
            .#..
            .##B
            """
        );

        // Act
        var viewModel = new GameViewModel(
            SampleGames.Create(),
            map,
            towerKinds: [],
            highScoreStore: new SampleHighScoreStore(),
            tileSize: 32
        );

        // Assert
        Assert.Equal(128, viewModel.BoardWidth);
        Assert.Equal(96, viewModel.BoardHeight);
    }

    [Fact]
    public void Update_NewEnemyInGame_AddsItsViewModelOnce()
    {
        // Arrange
        var game = SampleGames.Create();
        var viewModel = new GameViewModel(
            game,
            MapLoader.Parse("S##B"),
            towerKinds: [],
            highScoreStore: new SampleHighScoreStore(),
            tileSize: 32
        );
        game.AddEnemy(SampleEnemies.At());

        // Act: two ticks, the enemy must not be added twice
        viewModel.Update(0.1);
        viewModel.Update(0.1);

        // Assert
        Assert.Single(viewModel.Enemies);
    }

    [Fact]
    public void Update_EnemyAlreadyShown_RefreshesItsViewModel()
    {
        // Arrange: a first tick creates the enemy view model
        var game = SampleGames.Create();
        var viewModel = new GameViewModel(
            game,
            MapLoader.Parse("S##B"),
            towerKinds: [],
            highScoreStore: new SampleHighScoreStore(),
            tileSize: 32
        );
        game.AddEnemy(SampleEnemies.At());
        viewModel.Update(0.1);
        var changedProperties = new List<string?>();
        viewModel.Enemies[0].PropertyChanged += (_, e) => changedProperties.Add(e.PropertyName);

        // Act
        viewModel.Update(0.1);

        // Assert
        Assert.Contains(nameof(EnemyViewModel.X), changedProperties);
    }

    [Fact]
    public void Update_EnemyLeftTheGame_RemovesItsViewModel()
    {
        // Arrange: a first tick creates the enemy view model
        var game = SampleGames.Create();
        var viewModel = new GameViewModel(
            game,
            MapLoader.Parse("S##B"),
            towerKinds: [],
            highScoreStore: new SampleHighScoreStore(),
            tileSize: 32
        );
        game.AddEnemy(SampleEnemies.At());
        viewModel.Update(0.1);

        // Act: a long tick, the enemy reaches the base and leaves the game
        viewModel.Update(10);

        // Assert
        Assert.Empty(viewModel.Enemies);
    }

    [Fact]
    public void Update_NewTowerInGame_AddsItsViewModelOnce()
    {
        // Arrange
        var game = SampleGames.Create();
        var viewModel = new GameViewModel(
            game,
            MapLoader.Parse("S##B"),
            towerKinds: [],
            highScoreStore: new SampleHighScoreStore(),
            tileSize: 32
        );
        game.AddTower(SampleTowers.At());

        // Act: two ticks, the tower must not be added twice
        viewModel.Update(0.1);
        viewModel.Update(0.1);

        // Assert
        Assert.Single(viewModel.Towers);
    }

    [Fact]
    public void GoldAndBaseHealth_NewGame_ReturnGameValues()
    {
        // Act
        var viewModel = new GameViewModel(
            SampleGames.Create(baseHealth: 20, startingGold: 50),
            MapLoader.Parse("S##B"),
            towerKinds: [],
            highScoreStore: new SampleHighScoreStore(),
            tileSize: 32
        );

        // Assert
        Assert.Equal(50, viewModel.Gold);
        Assert.Equal(20, viewModel.BaseHealth);
    }

    [Fact]
    public void Update_AnyTick_NotifiesGoldAndBaseHealthChanged()
    {
        // Arrange
        var viewModel = new GameViewModel(
            SampleGames.Create(),
            MapLoader.Parse("S##B"),
            towerKinds: [],
            highScoreStore: new SampleHighScoreStore(),
            tileSize: 32
        );
        var changedProperties = new List<string?>();
        viewModel.PropertyChanged += (_, e) => changedProperties.Add(e.PropertyName);

        // Act
        viewModel.Update(0.1);

        // Assert
        Assert.Contains(nameof(GameViewModel.Gold), changedProperties);
        Assert.Contains(nameof(GameViewModel.BaseHealth), changedProperties);
    }

    [Fact]
    public void Update_BaseDestroyed_ShowsGameOver()
    {
        // Arrange
        var game = SampleGames.Create(baseHealth: 1);
        var viewModel = new GameViewModel(
            game,
            MapLoader.Parse("S##B"),
            towerKinds: [],
            highScoreStore: new SampleHighScoreStore(),
            tileSize: 32
        );
        game.AddEnemy(SampleEnemies.At());
        var changedProperties = new List<string?>();
        viewModel.PropertyChanged += (_, e) => changedProperties.Add(e.PropertyName);

        // Act: a long tick, the enemy reaches the base and destroys it
        viewModel.Update(10);

        // Assert
        Assert.Contains(nameof(GameViewModel.IsGameEnded), changedProperties);
        Assert.True(viewModel.IsGameEnded);
        Assert.Equal("Game over", viewModel.GameEndedMessage);
    }

    [Fact]
    public void SelectTowerKindCommand_TowerKind_BecomesTheSelectedOne()
    {
        // Arrange
        var archer = SampleTowerStats.Create();
        var viewModel = new GameViewModel(
            SampleGames.Create(),
            MapLoader.Parse("S##B"),
            towerKinds: [archer],
            highScoreStore: new SampleHighScoreStore(),
            tileSize: 32
        );

        // Act
        viewModel.SelectTowerKindCommand.Execute(archer);

        // Assert
        Assert.Equal(archer, viewModel.SelectedTowerKind);
    }

    [Fact]
    public void BuildTowerCommand_KindSelectedAndBuildableTile_BuildsTheTower()
    {
        // Arrange: 100 gold, the archer selected, tile (0, 1) is buildable
        var map = MapLoader.Parse(
            """
            S##B
            ....
            """
        );
        var archer = SampleTowerStats.Create(cost: 50);
        var viewModel = new GameViewModel(
            SampleGames.Create(startingGold: 100),
            map,
            towerKinds: [archer],
            highScoreStore: new SampleHighScoreStore(),
            tileSize: 32
        );
        viewModel.SelectTowerKindCommand.Execute(archer);
        TileViewModel tile = viewModel.Tiles.Single(tile => (tile.Column == 0) && (tile.Row == 1));

        // Act: build, then one tick so the new tower gets its view model
        viewModel.BuildTowerCommand.Execute(tile);
        viewModel.Update(0.1);

        // Assert
        Assert.Single(viewModel.Towers);
        Assert.Equal(50, viewModel.Gold);
    }

    [Fact]
    public void UpgradeSelectedTowerCommand_EnoughGold_RaisesItsLevel()
    {
        // Arrange: 100 gold, an archer built for 50 then selected, upgrade costs 30
        var map = MapLoader.Parse(
            """
            S##B
            ....
            """
        );
        var archer = SampleTowerStats.Create(cost: 50, upgradeCost: 30);
        var viewModel = new GameViewModel(
            SampleGames.Create(startingGold: 100),
            map,
            towerKinds: [archer],
            highScoreStore: new SampleHighScoreStore(),
            tileSize: 32
        );
        viewModel.SelectTowerKindCommand.Execute(archer);
        viewModel.BuildTowerCommand.Execute(
            viewModel.Tiles.Single(tile => (tile.Column == 0) && (tile.Row == 1))
        );
        viewModel.Update(0.1);
        viewModel.SelectTowerCommand.Execute(viewModel.Towers[0]);

        // Act
        viewModel.UpgradeSelectedTowerCommand.Execute(null);

        // Assert
        Assert.Equal(2, viewModel.Towers[0].Level);
        Assert.Equal(20, viewModel.Gold);
    }

    [Fact]
    public void SellSelectedTowerCommand_SelectedTower_RemovesItAndRefunds()
    {
        // Arrange: 100 gold, an archer built for 50 then selected
        var map = MapLoader.Parse(
            """
            S##B
            ....
            """
        );
        var archer = SampleTowerStats.Create(cost: 50);
        var viewModel = new GameViewModel(
            SampleGames.Create(startingGold: 100),
            map,
            towerKinds: [archer],
            highScoreStore: new SampleHighScoreStore(),
            tileSize: 32
        );
        viewModel.SelectTowerKindCommand.Execute(archer);
        viewModel.BuildTowerCommand.Execute(
            viewModel.Tiles.Single(tile => (tile.Column == 0) && (tile.Row == 1))
        );
        viewModel.Update(0.1);
        viewModel.SelectTowerCommand.Execute(viewModel.Towers[0]);

        // Act
        viewModel.SellSelectedTowerCommand.Execute(null);

        // Assert: 50 left + 50 / 2 back, and nothing selected anymore
        Assert.Empty(viewModel.Towers);
        Assert.Equal(75, viewModel.Gold);
        Assert.Null(viewModel.SelectedTower);
    }

    [Fact]
    public void ChangeTargetingCommand_Weakest_SelectedTowerTargetsTheWeakest()
    {
        // Arrange: an archer built then selected
        var map = MapLoader.Parse(
            """
            S##B
            ....
            """
        );
        var archer = SampleTowerStats.Create(cost: 50);
        var viewModel = new GameViewModel(
            SampleGames.Create(startingGold: 100),
            map,
            towerKinds: [archer],
            highScoreStore: new SampleHighScoreStore(),
            tileSize: 32
        );
        viewModel.SelectTowerKindCommand.Execute(archer);
        viewModel.BuildTowerCommand.Execute(
            viewModel.Tiles.Single(tile => (tile.Column == 0) && (tile.Row == 1))
        );
        viewModel.Update(0.1);
        viewModel.SelectTowerCommand.Execute(viewModel.Towers[0]);
        var weakest = viewModel.TargetingStrategies.Single(targetingStrategy =>
            targetingStrategy.Name == "Weakest"
        );

        // Act
        viewModel.ChangeTargetingCommand.Execute(weakest);

        // Assert
        Assert.Equal("Weakest", viewModel.Towers[0].TargetingStrategyName);
    }

    [Fact]
    public void CancelSelectionCommand_KindSelected_ClearsIt()
    {
        // Arrange
        var archer = SampleTowerStats.Create();
        var viewModel = new GameViewModel(
            SampleGames.Create(),
            MapLoader.Parse("S##B"),
            towerKinds: [archer],
            highScoreStore: new SampleHighScoreStore(),
            tileSize: 32
        );
        viewModel.SelectTowerKindCommand.Execute(archer);

        // Act
        viewModel.CancelSelectionCommand.Execute(null);

        // Assert
        Assert.Null(viewModel.SelectedTowerKind);
    }

    [Fact]
    public void SaveScoreCommand_NameTyped_SavesTheScoreUnderThatName()
    {
        // Arrange: a base with 1 health, an enemy reaches it and ends the game
        var game = SampleGames.Create(baseHealth: 1);
        var store = new SampleHighScoreStore();
        var viewModel = new GameViewModel(
            game,
            MapLoader.Parse("S##B"),
            towerKinds: [],
            highScoreStore: store,
            tileSize: 32
        );
        game.AddEnemy(SampleEnemies.At());
        viewModel.Update(10);
        viewModel.PlayerName = "Neo";

        // Act
        viewModel.SaveScoreCommand.Execute(null);

        // Assert: saved under the typed name, shown, and the form is done
        HighScore line = Assert.Single(store.Saved);
        Assert.Equal("Neo", line.PlayerName);
        Assert.Single(viewModel.HighScores);
        Assert.True(viewModel.IsScoreSaved);
    }

    [Fact]
    public void CastFreezeCommand_Ready_StartsTheCooldown()
    {
        // Arrange
        var viewModel = new GameViewModel(
            SampleGames.Create(),
            MapLoader.Parse("S##B"),
            towerKinds: [],
            highScoreStore: new SampleHighScoreStore(),
            tileSize: 32
        );

        // Act
        viewModel.CastFreezeCommand.Execute(null);

        // Assert
        Assert.Equal(20, viewModel.FreezeCooldownLeft);
    }
}
