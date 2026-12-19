namespace TowerDefence.Models.Map;

public class MapModel
{
    private readonly TileType[,] _tiles;

    public MapModel(TileType[,] tiles)
    {
        _tiles = tiles;
    }

    public TileType GetTileAt(int x, int y) => _tiles[x, y];
}
