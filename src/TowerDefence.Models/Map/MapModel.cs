namespace TowerDefence.Models.Map;

public class MapModel
{
    private readonly TileType[,] _tiles;

    public MapModel(TileType[,] tiles)
    {
        _tiles = tiles;
        Spawn = FindTilePosition(TileType.Spawn);
        Base = FindTilePosition(TileType.Base);
    }

    public Position Spawn { get; }

    public Position Base { get; }

    public TileType GetTileAt(int x, int y) => _tiles[x, y];

    // Position of the first tile of this type, a map without it throw Exception
    private Position FindTilePosition(TileType type)
    {
        for (int row = 0; row < _tiles.GetLength(0); row++)
        {
            for (int col = 0; col < _tiles.GetLength(1); col++)
            {
                if (_tiles[row, col] == type)
                    return new Position(row, col);
            }
        }

        throw new ArgumentException($"The map has no {type} tile");
    }
}
