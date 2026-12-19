using TowerDefence.Models.Enemies;

namespace TowerDefence.Models.Tests.Helpers;

public class SampleEnemyFactory : IEnemyFactory
{
    public EnemyModel Create(string enemy) => SampleEnemies.At();
}
