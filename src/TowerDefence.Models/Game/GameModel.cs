using TowerDefence.Models.Enemies;
using TowerDefence.Models.Towers;

namespace TowerDefence.Models.Game;

public class GameModel
{
    private readonly List<EnemyModel> _enemies = [];
    private readonly List<TowerModel> _towers = [];

    public GameModel(HomeBaseModel homeBase, PlayerModel player)
    {
        HomeBase = homeBase;
        Player = player;
    }

    public HomeBaseModel HomeBase { get; }

    public PlayerModel Player { get; }

    // Read-only views of the lists: only GameModel can add or remove enemies and towers
    public IReadOnlyList<EnemyModel> Enemies => _enemies;

    public IReadOnlyList<TowerModel> Towers => _towers;

    public void AddEnemy(EnemyModel enemy) => _enemies.Add(enemy);

    public void AddTower(TowerModel tower) => _towers.Add(tower);

    public void Update(double deltaTime)
    {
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
}
