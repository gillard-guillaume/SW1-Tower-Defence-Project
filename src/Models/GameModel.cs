using System.Collections.Generic;

namespace TowerDefence.Models;

public class GameModel
{
    public PlayerModel Player { get; private set; }
    public BaseModel Base { get; private set; }
    public List<TowerModel> Towers { get; private set; } = new();
    public List<EnemyModel> Enemies { get; private set; } = new();

    public GameModel(PlayerModel player, BaseModel gameBase)
    {
        Player = player;
        Base = gameBase;
    }
}
