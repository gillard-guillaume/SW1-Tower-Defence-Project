using TowerDefence.Models.Enemies;

namespace TowerDefence.Models.Waves;

public class Wave
{
    private readonly IReadOnlyList<SpawnGroup> _groups;
    private readonly IEnemyFactory _enemyFactory;
    private double _elapsedTime;

    public Wave(IReadOnlyList<SpawnGroup> groups, IEnemyFactory enemyFactory)
    {
        _groups = groups;
        _enemyFactory = enemyFactory;
    }

    public IReadOnlyList<EnemyModel> Update(double deltaTime)
    {
        _elapsedTime += deltaTime;

        List<EnemyModel> spawned = [];
        foreach (var group in _groups)
        {
            if (_elapsedTime >= group.StartTime)
                spawned.Add(_enemyFactory.Create(group.Enemy));
        }

        return spawned;
    }
}
