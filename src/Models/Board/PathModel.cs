using System;
using System.Collections.Generic;
using System.Linq;

namespace TowerDefence.Models;

public class PathModel
{
    public IReadOnlyList<TileModel> Tiles { get; }

    public PathModel(IEnumerable<TileModel> tiles)
    {
        ArgumentNullException.ThrowIfNull(tiles);
        Tiles = tiles.ToList();
    }
}
