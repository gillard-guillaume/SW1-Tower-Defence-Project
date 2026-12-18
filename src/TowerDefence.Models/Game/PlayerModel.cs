using System;
using System.Collections.Generic;

namespace TowerDefence.Models.Game;

public class PlayerModel
{
    public string UserName { get; private set; }
    public int Gold { get; private set; }
    public int BaseLevel { get; private set; }
    public int BestScore { get; private set; }
    public Dictionary<string, int> TowerLevelDic { get; } = new();

    public PlayerModel(string userName)
    {
        UserName = !string.IsNullOrWhiteSpace(userName)
            ? userName
            : throw new ArgumentException("UserName cannot be empty :", nameof(userName));
    }

    public bool SpendGold(int amount)
    {
        if (amount <= 0 || Gold < amount)
            return false;

        Gold -= amount;
        return true;
    }
}
