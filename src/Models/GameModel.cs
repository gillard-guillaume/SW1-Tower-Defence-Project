using System.Collections.Generic;

namespace TowerDefence.Models;

public enum GameState
{
    Running,
    Won,
    Lost,
}

public class GameModel
{
    public PlayerModel Player { get; private set; }
    public GameState GameState { get; set; }
    public BaseModel Base { get; private set; }
    public List<TowerModel> Towers { get; private set; } = new();
    public List<EnemyModel> Enemies { get; private set; } = new();

    public GameModel(PlayerModel player, BaseModel gameBase)
    {
        Player = player;
        GameState = GameState.Running;
        Base = gameBase;
    }
}
