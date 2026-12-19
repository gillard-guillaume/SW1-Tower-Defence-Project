using TowerDefence.Models.Enemies;
using TowerDefence.Models.Towers;
using TowerDefence.Models.Waves;

namespace TowerDefence.Models.Game;

public class GameModel
{
    private readonly List<EnemyModel> _enemies = [];
    private readonly List<TowerModel> _towers = [];
    private readonly IReadOnlyList<Wave> _waves;
    private int _currentWaveIndex;

    public GameModel(IReadOnlyList<Wave> waves, HomeBaseModel homeBase, PlayerModel player)
    {
        _waves = waves;
        HomeBase = homeBase;
        Player = player;
    }

    // Observer: subscribers (the ViewModel) get notified when the base is destroyed, only GameModel can raise it
    // Not a Properties !
    public event EventHandler? GameLost;

    public HomeBaseModel HomeBase { get; }

    public PlayerModel Player { get; }
    public GameState State { get; private set; } = GameState.Running;

    // Read-only views of the lists: only GameModel can add or remove enemies and towers
    public IReadOnlyList<EnemyModel> Enemies => _enemies;

    public IReadOnlyList<TowerModel> Towers => _towers;

    public void AddEnemy(EnemyModel enemy) => _enemies.Add(enemy);

    public void AddTower(TowerModel tower) => _towers.Add(tower);

    public void Update(double deltaTime)
    {
        // The game is over: nothing moves anymore
        if (State != GameState.Running)
            return;

        // The next wave starts once the current one has spawned all its enemies and none is left in the game
        if (CanStartNextWave())
            _currentWaveIndex++;

        // The current wave adds its new enemies first, so they move in the same tick
        if (_currentWaveIndex < _waves.Count)
            _enemies.AddRange(_waves[_currentWaveIndex].Update(deltaTime));

        // Enemies move first so towers aim at their current positions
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
        if (HomeBase.IsDestroyed)
        {
            State = GameState.Lost;
            // Notify every subscriber, ?. skips it when nobody subscribed
            GameLost?.Invoke(this, EventArgs.Empty);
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
        }
        _enemies.RemoveAll(enemy => enemy.IsDead);
    }

    private bool CanStartNextWave() =>
        _currentWaveIndex < _waves.Count
        && _waves[_currentWaveIndex].HasSpawnedAllEnemies
        && _enemies.Count == 0;
}
