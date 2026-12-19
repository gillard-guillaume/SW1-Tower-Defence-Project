using TowerDefence.Models.Enemies;

namespace TowerDefence.Models.Game;

public class GameModel
{
    private readonly List<EnemyModel> _enemies = [];

    public GameModel(HomeBaseModel homeBase, PlayerModel player)
    {
        HomeBase = homeBase;
        Player = player;
    }

    public HomeBaseModel HomeBase { get; }

    public PlayerModel Player { get; }

    // Read-only view of _enemies, so only GameModel can add or remove enemies
    public IReadOnlyList<EnemyModel> Enemies => _enemies;

    public void AddEnemy(EnemyModel enemy) => _enemies.Add(enemy);

    public void Update(double deltaTime)
    {
        foreach (var enemy in _enemies)
        {
            enemy.Move(deltaTime);
        }
    }
}
