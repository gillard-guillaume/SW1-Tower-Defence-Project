using System;
using System.Collections.Generic;
using System.Linq;

namespace TowerDefence.Models;

public class PathGraphModel
{
    public IReadOnlyDictionary<Coord, IReadOnlyList<Coord>> Connections { get; }
    public IReadOnlyList<Coord> SpawnPositions { get; }

    public PathGraphModel(
        IDictionary<Coord, IEnumerable<Coord>> connections,
        IEnumerable<Coord> spawnPositions
    )
    {
        ArgumentNullException.ThrowIfNull(connections);
        ArgumentNullException.ThrowIfNull(spawnPositions);

        Connections = connections.ToDictionary(
            entry => entry.Key,
            entry => (IReadOnlyList<Coord>)entry.Value.ToList()
        );

        SpawnPositions = spawnPositions.ToList();
    }
}
