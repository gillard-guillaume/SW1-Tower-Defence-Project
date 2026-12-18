using TowerDefence.Models.Enemies;
using TowerDefence.Models.Towers;

namespace TowerDefence.Models.Game;

public enum GameState
{
    Running,
    Won,
    Lost,
}

public class GameModel
{
    private readonly List<TowerModel> _towers = new();
    private readonly List<EnemyModel> _enemies = new();

    public PlayerModel Player { get; }
    public MapModel Map { get; }
    public GameState GameState { get; private set; }
    public HomeBaseModel Base { get; }

    public IReadOnlyCollection<TowerModel> Towers => _towers.AsReadOnly();

    public IReadOnlyCollection<EnemyModel> Enemies => _enemies.AsReadOnly();

    public GameModel(PlayerModel player, MapModel map, HomeBaseModel gameBase)
    {
        ArgumentNullException.ThrowIfNull(player);
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(gameBase);

        Player = player;
        Map = map;
        Base = gameBase;
        GameState = GameState.Running;
    }

    public bool TryBuildTower(TowerModel tower, int cost)
    {
        ArgumentNullException.ThrowIfNull(tower);
        if (GameState != GameState.Running)
            throw new AccessViolationException("Cannot build Tower when not in a Game");

        if (Player.TrySpendGold(cost))
        {
            _towers.Add(tower);
            return true;
        }
        return false;
    }
}
