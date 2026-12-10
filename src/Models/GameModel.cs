using System;
using System.Collections.Generic;

namespace TowerDefence.Models;

public class GameModel
{
    public PlayerModel Player {get; set;}
    public BaseModel Base{get; set;}
    public List<TowerModel> Towers {get; set;} = new();
    public List<EnemyModel> Enemies {get; set;} = new();


    public GameModel()
    {
        
    }
}