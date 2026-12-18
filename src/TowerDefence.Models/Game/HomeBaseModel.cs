namespace TowerDefence.Models.Game;

public class HomeBaseModel
{
    public HomeBaseModel(int maxHealth)
    {
        Health = maxHealth;
    }

    public int Health { get; private set; }
    public bool IsDestroyed => Health <= 0;

    public void TakeDamage(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        int newHealth = Health - amount;
        Health = newHealth < 0 ? 0 : newHealth;
    }
}
