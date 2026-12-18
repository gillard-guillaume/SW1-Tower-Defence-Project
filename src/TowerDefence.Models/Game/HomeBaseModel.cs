using TowerDefence.Models.Combat;

namespace TowerDefence.Models.Game;

public class HomeBaseModel
{
    private readonly HealthPoints _healthPoints;

    public HomeBaseModel(int maxHealth)
    {
        _healthPoints = new HealthPoints(maxHealth);
    }

    public int Health => _healthPoints.Current;
    public bool IsDestroyed => _healthPoints.IsDepleted;

    public void TakeDamage(int amount) => _healthPoints.TakeDamage(amount);
}
