using System;
using System.Collections.Generic;
using System.Linq;

namespace TowerDefence.Models;

public record struct Coord(int Row, int Column);

public class MapModel
{
    public IReadOnlyDictionary<Coord, TileModel> Map { get; }

    public int Width { get; }
    public int Height { get; }

    public PathGraphModel PathGraph { get; }

    public MapModel(
        int width,
        int height,
        Dictionary<Coord, TileModel> map,
        PathGraphModel pathGraph
    )
    {
        if (width <= 0)
            throw new ArgumentOutOfRangeException(nameof(width));

        if (height <= 0)
            throw new ArgumentOutOfRangeException(nameof(height));

        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(pathGraph);

        Width = width;
        Height = height;
        Map = new Dictionary<Coord, TileModel>(map);
        PathGraph = pathGraph;
    }
}
