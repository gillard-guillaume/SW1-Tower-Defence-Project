using TowerDefence.Models.Game;
using TowerDefence.Models.Tests.Helpers;
using TowerDefence.Models.Towers;
using TowerDefence.Models.Towers.AttackEffects;

namespace TowerDefence.Models.Tests.Game;

public class GameModelTests
{
    [Fact]
    public void Update_EnemyOnRoute_MovesEnemy()
    {
        // Arrange: route of 10 tiles, speed 1 tile per second
        var enemy = SampleEnemies.OnRoute(route: [new(0, 0), new(10, 0)], speed: 1);
        var game = SampleGames.Create();
        game.AddEnemy(enemy);

        // Act: 2 seconds pass
        game.Update(deltaTime: 2);

        // Assert: 10 - 2 = 8 tiles left
        Assert.Equal(8, enemy.RemainingDistance);
    }

    [Fact]
    public void Update_EnemyInTowerRange_TowerDamagesEnemy()
    {
        // Arrange: tower at (0, 0) with range 3 and 4 damage, enemy 2 tiles away
        var tower = SampleTowers.AtOrigin(range: 3, attackEffect: new DamageEffect(damage: 4));
        var enemy = SampleEnemies.At(x: 2, maxHealth: 10);
        var game = SampleGames.Create();
        game.AddEnemy(enemy);
        game.AddTower(tower);

        // Act
        game.Update(deltaTime: 0.1);

        // Assert: 10 - 4 = 6
        Assert.Equal(6, enemy.Health);
    }

    [Fact]
    public void Update_EnemyKilled_RemovedFromGame()
    {
        // Arrange: tower deals 4 damage, enemy has 4 health
        var tower = SampleTowers.AtOrigin(range: 3, attackEffect: new DamageEffect(damage: 4));
        var enemy = SampleEnemies.At(x: 2, maxHealth: 4);
        var game = SampleGames.Create();
        game.AddEnemy(enemy);
        game.AddTower(tower);

        // Act
        game.Update(deltaTime: 0.1);

        // Assert
        Assert.Empty(game.Enemies);
    }

    [Fact]
    public void Update_EnemyKilled_PlayerEarnsBounty()
    {
        // Arrange: tower kills the enemy in one shot, enemy is worth 5 gold
        var tower = SampleTowers.AtOrigin(range: 3, attackEffect: new DamageEffect(damage: 4));
        var enemy = SampleEnemies.At(x: 2, maxHealth: 4, bounty: 5);
        var game = SampleGames.Create(startingGold: 0);
        game.AddEnemy(enemy);
        game.AddTower(tower);

        // Act
        game.Update(deltaTime: 0.1);

        // Assert
        Assert.Equal(5, game.Player.Gold);
    }

    [Fact]
    public void Update_EnemyReachesBase_DamagesBaseAndIsRemoved()
    {
        // Arrange: base 1 tile away, enemy deals 3 damage to it
        var enemy = SampleEnemies.OnRoute(route: [new(0, 0), new(1, 0)], speed: 1, damageToBase: 3);
        var game = SampleGames.Create(baseHealth: 10);
        game.AddEnemy(enemy);

        // Act: 2 seconds, enough to arrive
        game.Update(deltaTime: 2);

        // Assert: 10 - 3 = 7, and the enemy is gone
        Assert.Equal(7, game.HomeBase.Health);
        Assert.Empty(game.Enemies);
    }

    [Fact]
    public void Update_BaseDestroyed_RaisesStateChangedToLost()
    {
        // Arrange: enemy deals 10 damage to a base with 10 health
        var enemy = SampleEnemies.OnRoute(route: [new(0, 0), new(1, 0)], damageToBase: 10);
        var game = SampleGames.Create(baseHealth: 10);
        game.AddEnemy(enemy);
        var gameLost = false;
        // Subscribe a function that runs only when GameModel invokes StateChanged
        game.StateChanged += (_, state) => gameLost = (state == GameState.Lost);

        // Act
        game.Update(deltaTime: 2);

        // Assert
        Assert.True(gameLost);
    }

    [Fact]
    public void Update_AfterGameLost_DoesNotRaiseStateChangedAgain()
    {
        // Arrange: base destroyed on the first update
        var enemy = SampleEnemies.OnRoute(route: [new(0, 0), new(1, 0)], damageToBase: 10);
        var game = SampleGames.Create(baseHealth: 10);
        game.AddEnemy(enemy);
        var stateChangedCount = 0;
        // Subscribe a function that counts each time GameModel invokes StateChanged
        game.StateChanged += (_, _) => stateChangedCount++;

        // Act: two ticks
        game.Update(deltaTime: 2);
        game.Update(deltaTime: 2);

        // Assert: raised only once
        Assert.Equal(1, stateChangedCount);
    }

    [Fact]
    public void Update_FirstWave_SpawnsItsEnemies()
    {
        // Arrange: one wave with one runner at the wave start
        var game = SampleGames.Create(waves: [SampleWaves.OneEnemy()]);

        // Act
        game.Update(deltaTime: 0.1);

        // Assert
        Assert.Single(game.Enemies);
    }

    [Fact]
    public void Update_FirstWaveCleared_StartsNextWave()
    {
        // Arrange: two waves of one runner each, the first runner is killed and removed
        var game = SampleGames.Create(waves: [SampleWaves.OneEnemy(), SampleWaves.OneEnemy()]);
        game.Update(deltaTime: 0.1);
        game.Enemies[0].TakeDamage(100);
        game.Update(deltaTime: 0.1);
        Assert.Empty(game.Enemies);

        // Act: the next tick starts the second wave
        game.Update(deltaTime: 0.1);

        // Assert: the runner of the second wave is in the game
        Assert.Single(game.Enemies);
    }

    [Fact]
    public void Update_LastWaveCleared_RaisesStateChangedToWon()
    {
        // Arrange: one wave of one runner, killed and removed
        var game = SampleGames.Create(waves: [SampleWaves.OneEnemy()]);
        var gameWon = false;
        // Subscribe a function that runs only when GameModel invokes StateChanged
        game.StateChanged += (_, state) => gameWon = (state == GameState.Won);
        game.Update(deltaTime: 0.1);
        game.Enemies[0].TakeDamage(100);
        game.Update(deltaTime: 0.1);

        // Act: the next tick sees that the last wave is cleared
        game.Update(deltaTime: 0.1);

        // Assert
        Assert.True(gameWon);
    }

    [Fact]
    public void TryBuildTower_BuildableTileAndEnoughGold_BuildsItAndPays()
    {
        // Arrange: 100 gold, a tower costing 50, tile (0, 1) is buildable
        var game = SampleGames.Create(startingGold: 100);

        // Act
        bool built = game.TryBuildTower(SampleTowerStats.Create(cost: 50), new(0, 1));

        // Assert
        Assert.True(built);
        Assert.Single(game.Towers);
        Assert.Equal(50, game.Player.Gold);
    }

    [Fact]
    public void TryBuildTower_PathTile_BuildsNothing()
    {
        // Arrange: tile (1, 0) is on the path
        var game = SampleGames.Create(startingGold: 100);

        // Act
        bool built = game.TryBuildTower(SampleTowerStats.Create(), new(1, 0));

        // Assert
        Assert.False(built);
        Assert.Empty(game.Towers);
        Assert.Equal(100, game.Player.Gold);
    }

    [Fact]
    public void TryBuildTower_TileAlreadyTaken_BuildsNothing()
    {
        // Arrange: a first tower on (0, 1)
        var game = SampleGames.Create(startingGold: 100);
        game.TryBuildTower(SampleTowerStats.Create(cost: 50), new(0, 1));

        // Act
        bool built = game.TryBuildTower(SampleTowerStats.Create(cost: 50), new(0, 1));

        // Assert
        Assert.False(built);
        Assert.Single(game.Towers);
        Assert.Equal(50, game.Player.Gold);
    }

    [Fact]
    public void TryBuildTower_NotEnoughGold_BuildsNothing()
    {
        // Arrange: 30 gold for a tower costing 50
        var game = SampleGames.Create(startingGold: 30);

        // Act
        bool built = game.TryBuildTower(SampleTowerStats.Create(cost: 50), new(0, 1));

        // Assert
        Assert.False(built);
        Assert.Empty(game.Towers);
        Assert.Equal(30, game.Player.Gold);
    }

    [Fact]
    public void TryUpgradeTower_EnoughGold_RaisesItsLevelAndPays()
    {
        // Arrange: 100 gold, a tower costing 50 and 30 to upgrade
        var game = SampleGames.Create(startingGold: 100);
        game.TryBuildTower(SampleTowerStats.Create(cost: 50, upgradeCost: 30), new(0, 1));
        TowerModel tower = game.Towers[0];

        // Act
        bool upgraded = game.TryUpgradeTower(tower);

        // Assert
        Assert.True(upgraded);
        Assert.Equal(2, tower.Level);
        Assert.Equal(20, game.Player.Gold);
    }

    [Fact]
    public void SellTower_UpgradedTower_RemovesItAndRefundsHalfItsCost()
    {
        // Arrange: 100 gold, built for 50 and upgraded for 30, so 20 left and 80 spent
        var game = SampleGames.Create(startingGold: 100);
        game.TryBuildTower(SampleTowerStats.Create(cost: 50, upgradeCost: 30), new(0, 1));
        TowerModel tower = game.Towers[0];
        game.TryUpgradeTower(tower);

        // Act
        game.SellTower(tower);

        // Assert: 20 + 80 / 2
        Assert.Empty(game.Towers);
        Assert.Equal(60, game.Player.Gold);
    }

    [Fact]
    public void Score_EnemyKilled_IsBountiesPlusBaseHealthBonus()
    {
        // Arrange: base at 20 health, a tower that kills an enemy worth 5
        var game = SampleGames.Create(baseHealth: 20);
        game.AddTower(SampleTowers.AtOrigin());
        game.AddEnemy(SampleEnemies.At(x: 1, maxHealth: 1, bounty: 5));

        // Act
        game.Update(0.1);

        // Assert: 5 + 20 × 10
        Assert.Equal(205, game.Score);
    }
}
