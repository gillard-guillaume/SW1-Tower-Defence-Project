using System;
using System.Collections.Generic;


class PlayerModel
{
    public string UserName {get; set;}
    public int Gold;
    public int BaseLevel;
    public int BestScore;
    public Dictionary<string, int> TowerLevelDic {get; set;} = new();

    public PlayerModel()
    {
        
    }
}