namespace TowerDefence.Models.Enemies;

// An interface so Wave can be tested with a fake factory that returns chosen enemies
public interface IEnemyFactory
{
    EnemyModel Create(string enemy);
}
