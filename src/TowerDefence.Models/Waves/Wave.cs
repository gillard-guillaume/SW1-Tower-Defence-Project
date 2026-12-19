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
        for (int i = 0; i < _spawnGroups.Count; i++)
        {
            // Spawn the group only once
            if (_spawnedCounts[i] == 0 && _elapsedTime >= _spawnGroups[i].StartTime)
            {
                toSpawn.Add(_enemyFactory.Create(_spawnGroups[i].Enemy));
                _spawnedCounts[i]++;
            }
        }

        return toSpawn;
    }
}
