using TowerDefence.Models.Enemies;

namespace TowerDefence.Models.Waves;

public class Wave
{
    private readonly IReadOnlyList<SpawnGroup> _spawnGroups;
    private readonly IEnemyFactory _enemyFactory;
    private readonly int[] _spawnedCounts;
    private double _elapsedTime;

    public Wave(IReadOnlyList<SpawnGroup> spawnGroups, IEnemyFactory enemyFactory)
    {
        _spawnGroups = spawnGroups;
        _enemyFactory = enemyFactory;
        _spawnedCounts = new int[spawnGroups.Count];
    }

    public IReadOnlyList<EnemyModel> Update(double deltaTime)
    {
        _elapsedTime += deltaTime;

        List<EnemyModel> toSpawn = [];
        foreach (var (groupIndex, group) in _spawnGroups.Index())
        {
            if (_spawnedCounts[groupIndex] >= group.Count)
                continue;

            double nextEnemySpawnTime =
                group.StartTime + _spawnedCounts[groupIndex] * group.SpawnInterval;
            if (_elapsedTime >= nextEnemySpawnTime)
            {
                toSpawn.Add(_enemyFactory.Create(group.Enemy));
                _spawnedCounts[groupIndex]++;
            }
        }

        return toSpawn;
    }
}
