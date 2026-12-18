namespace TowerDefence.Models.Combat;

public class HealthPoints
{
    public HealthPoints(int max)
    {
        Current = max;
    }

    public int Current { get; private set; }
    public bool IsDepleted => Current <= 0;

    public void TakeDamage(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        int newHealth = Current - amount;
        Current = newHealth < 0 ? 0 : newHealth;
    }
}
