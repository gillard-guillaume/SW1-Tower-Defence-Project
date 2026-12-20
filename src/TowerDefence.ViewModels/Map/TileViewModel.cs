using TowerDefence.Models.Map;

namespace TowerDefence.ViewModels.Map;

public class TileViewModel : ViewModelBase
{
    public TileViewModel(int x, int y, TileType type, double tileSize)
    {
        Column = x;
        Row = y;
        Type = type;
        Size = tileSize;
    }

    // Position in tiles, used to build a tower on this tile
    public int Column { get; }
    public int Row { get; }

    // Position in pixels, used to draw the tile
    public double X => Column * Size;
    public double Y => Row * Size;

    public TileType Type { get; }

    public double Size { get; }
}
