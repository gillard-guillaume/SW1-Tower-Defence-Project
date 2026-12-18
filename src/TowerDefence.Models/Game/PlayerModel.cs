namespace TowerDefence.Models.Game;

public class PlayerModel
{
    public PlayerModel(string userName, int startingGold)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userName);
        ArgumentOutOfRangeException.ThrowIfNegative(startingGold);

        UserName = userName;
        Gold = startingGold;
    }

    public string UserName { get; }
    public int Gold { get; private set; }

    public void EarnGold(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        Gold += amount;
    }

    public bool TrySpendGold(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        if (amount > Gold)
            return false;

        Gold -= amount;
        return true;
    }
}
