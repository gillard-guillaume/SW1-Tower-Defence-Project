namespace TowerDefence.Models;

public enum TileType
{
    BuildTile,
    PathTile,
    SpawnTile,
    BaseTile,
}

public class TileModel
{
    public int Row { get; }
    public int Column { get; }
    public TileType Type { get; }

    public TileModel(int row, int column, TileType type)
    {
        Row = row;
        Column = column;
        Type = type;
    }
}
