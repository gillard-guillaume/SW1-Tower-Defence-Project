using System;
using System.Collections.Generic;
using System.Linq;

namespace TowerDefence.Models;

public class BoardModel
{
    private readonly TileModel[,] _tiles;

    public int Width { get; }
    public int Height { get; }

    public IReadOnlyCollection<PathModel> Paths { get; }

    public BoardModel(int width, int height, IEnumerable<PathModel> paths)
    {
        if (width <= 0)
            throw new ArgumentOutOfRangeException(nameof(width));

        if (height <= 0)
            throw new ArgumentOutOfRangeException(nameof(height));

        ArgumentNullException.ThrowIfNull(paths);

        Width = width;
        Height = height;

        _tiles = new TileModel[height, width];
        Paths = Array.AsReadOnly(paths.ToArray());
    }
}
