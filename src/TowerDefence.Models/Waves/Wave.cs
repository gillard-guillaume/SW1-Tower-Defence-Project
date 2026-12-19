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
        ArgumentNullException.ThrowIfNull(spawnGroups);
        ArgumentNullException.ThrowIfNull(enemyFactory);
        foreach (var group in spawnGroups)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(group.Enemy);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(group.Count);
            ArgumentOutOfRangeException.ThrowIfNegative(group.SpawnInterval);
            ArgumentOutOfRangeException.ThrowIfNegative(group.StartTime);
        }

        _spawnGroups = spawnGroups;
        _enemyFactory = enemyFactory;
        _spawnedCounts = new int[spawnGroups.Count];
    }

    public bool HasSpawnedAllEnemies =>
        _spawnGroups
            .Index()
            .All(indexedGroup => _spawnedCounts[indexedGroup.Index] >= indexedGroup.Item.Count);

    public IReadOnlyList<EnemyModel> Update(double deltaTime)
    {
        _elapsedTime += deltaTime;

        List<EnemyModel> toSpawn = [];
        foreach (var (groupIndex, group) in _spawnGroups.Index())
        {
            while (IsNextEnemyDue(groupIndex, group))
            {
                toSpawn.Add(_enemyFactory.Create(group.Enemy));
                _spawnedCounts[groupIndex]++;
            }
        }

        return toSpawn;
    }

    private bool IsNextEnemyDue(int groupIndex, SpawnGroup group)
    {
        if (_spawnedCounts[groupIndex] >= group.Count)
            return false;

        double nextEnemySpawnTime =
            group.StartTime + _spawnedCounts[groupIndex] * group.SpawnInterval;
        return _elapsedTime >= nextEnemySpawnTime;
    }
}
