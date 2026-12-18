namespace TowerDefence.Models.Enemies;

public partial class EnemyModel
{
    public int Health { get; private set; }
    public bool IsDead => Health <= 0;

    public EnemyModel(int maxHealth)
    {
        Health = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        int newHealth = Health - amount;
        Health = (Health - amount) < 0 ? 0 : newHealth;
    }
}
