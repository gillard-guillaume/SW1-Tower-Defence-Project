namespace TowerDefence.Models.Enemies;

public interface IEnemyFactory
{
    EnemyModel Create(string enemy);
}
