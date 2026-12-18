using System;

namespace TowerDefence.Models.Enemies;

public partial class EnemyModel
{
    public int Health { get; private set; }

    public EnemyModel(int maxHealth)
    {
        Health = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        Health -= amount;
    }
}
