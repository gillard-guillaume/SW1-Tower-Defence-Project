using TowerDefence.Models.Enemies;
using TowerDefence.Models.Map;
using TowerDefence.Models.Spells;
using TowerDefence.Models.Towers;
using TowerDefence.Models.Waves;

namespace TowerDefence.Models.Game;

public class GameModel
{
    // Each health point the base still has at the end is worth this many points
    private const int PointsPerBaseHealth = 10;

    private readonly MapModel _map;
    private readonly List<EnemyModel> _enemies = [];
    private readonly List<TowerModel> _towers = [];
    private readonly IReadOnlyList<Wave> _waves;
    private readonly FreezeSpell _freezeSpell = new();
    private int _currentWaveIndex;
    private int _bountiesEarned;

    public GameModel(
        MapModel map,
        IReadOnlyList<Wave> waves,
        HomeBaseModel homeBase,
        PlayerModel player
    )
    {
        _map = map;
        _waves = waves;
        HomeBase = homeBase;
        Player = player;
    }

    // Observer: subscribers (the ViewModel) get notified when the game is won or lost, only GameModel can raise it
    public event EventHandler<GameState>? StateChanged;

    public HomeBaseModel HomeBase { get; }

    public PlayerModel Player { get; }

    public GameState State =>
        HomeBase.IsDestroyed
            ? GameState.Lost
            : (AllWavesCleared ? GameState.Won : GameState.Running);

    // Points from every kill, plus a bonus for a base that held well
    public int Score => _bountiesEarned + (HomeBase.Health * PointsPerBaseHealth);

    public double FreezeCooldownLeft => _freezeSpell.CooldownLeft;

    // Read-only views of the lists: only GameModel can add or remove enemies and towers
    public IReadOnlyList<EnemyModel> Enemies => _enemies;

    public IReadOnlyList<TowerModel> Towers => _towers;

    // The index only passes the last wave once no enemy is left, a game without waves cannot be won
    private bool AllWavesCleared => _waves.Count > 0 && _currentWaveIndex >= _waves.Count;

    private bool CanStartNextWave =>
        (_currentWaveIndex < _waves.Count)
        && _waves[_currentWaveIndex].HasSpawnedAllEnemies
        && (_enemies.Count == 0);

    public void AddEnemy(EnemyModel enemy) => _enemies.Add(enemy);

    public void AddTower(TowerModel tower) => _towers.Add(tower);

    public bool TryBuildTower(TowerStats towerStats, Position position)
    {
        // Towers only go on buildable tiles, the gold check comes after so nothing is paid for nothing
        if (_map.GetTileAt((int)position.X, (int)position.Y) != TileType.Buildable)
            return false;

        if (_towers.Any(tower => tower.Position == position))
            return false;

        if (!Player.TrySpendGold(towerStats.BuildCost))
            return false;

        _towers.Add(TowerFactory.Create(towerStats, position));
        return true;
    }

    public bool TryUpgradeTower(TowerModel tower)
    {
        // Last level reached: no upgrade, otherwise nextLevel holds the level to buy
        if (tower.NextLevel is not TowerLevel nextLevel)
            return false;

        if (!Player.TrySpendGold(nextLevel.Cost))
            return false;

        tower.Upgrade(TowerFactory.CreateAttackEffect(tower.Stats.AttackEffect, nextLevel));
        return true;
    }

    public void SellTower(TowerModel tower)
    {
        if (!_towers.Remove(tower))
            throw new ArgumentException("The tower is not in the game", nameof(tower));

        Player.EarnGold(tower.SellValue);
    }

    public bool TryCastFreeze() => _freezeSpell.TryCast(_enemies);

    public void Update(double deltaTime)
    {
        // The game is over: nothing moves anymore
        if (State != GameState.Running)
            return;

        // The spell cools down with the game time
        _freezeSpell.Update(deltaTime);

        // The next wave starts once the current one has spawned all its enemies and none is left in the game
        if (CanStartNextWave)
            _currentWaveIndex++;

        // Every wave is cleared: stop this tick
        if (State == GameState.Won)
        {
            StateChanged?.Invoke(this, State);
            return;
        }

        // The current wave adds its new enemies first, so they move in the same tick
        if (_currentWaveIndex < _waves.Count)
            _enemies.AddRange(_waves[_currentWaveIndex].Update(deltaTime));

        // Enemies move before towers shoot, so towers aim at their current positions
        foreach (var enemy in _enemies)
        {
            enemy.Move(deltaTime);
        }

        // Enemies reaching the base damage it and leave before towers shoot, so the player gets no bounty for them
        foreach (var enemy in _enemies.Where(enemy => enemy.HasReachedBase))
        {
            HomeBase.TakeDamage(enemy.DamageToBase);
        }
        _enemies.RemoveAll(enemy => enemy.HasReachedBase);

        // The game is over: stop this tick so towers do not shoot and no gold is earned after the loss
        if (State == GameState.Lost)
        {
            // Notify every subscriber, ?. skips it when nobody subscribed
            StateChanged?.Invoke(this, State);
            return;
        }

        foreach (var tower in _towers)
        {
            tower.Update(deltaTime, _enemies);
        }

        // Pay bounties before removing the dead, a foreach so EarnGold is not called with a Sum of 0 every tick
        foreach (var enemy in _enemies.Where(enemy => enemy.IsDead))
        {
            Player.EarnGold(enemy.Bounty);
            _bountiesEarned += enemy.Bounty;
        }
        _enemies.RemoveAll(enemy => enemy.IsDead);
    }
}
