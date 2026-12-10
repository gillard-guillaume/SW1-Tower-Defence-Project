using System;
using System.Collections.Generic;

namespace TowerDefence.Models;

public class PlayerModel
{
    public string UserName {get; private set;}
    public int Gold { get; private set; }
    public int BaseLevel { get; private set; }
    public int BestScore { get; private set; }
    public Dictionary<string, int> TowerLevelDic {get;} = new();

    public PlayerModel(string userName)
    {
        if (string.IsNullOrWhiteSpace(userName))
            throw new ArgumentException("Username cannot be empty");

        UserName = userName;
    }
}