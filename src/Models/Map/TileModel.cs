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
    public TileType Type { get; }

    public TileModel(TileType type)
    {
        Type = type;
    }
}
