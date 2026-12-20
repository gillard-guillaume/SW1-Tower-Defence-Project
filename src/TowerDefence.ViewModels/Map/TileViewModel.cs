using TowerDefence.Models.Map;

namespace TowerDefence.ViewModels.Map;

public class TileViewModel : ViewModelBase
{
    private readonly int _x;
    private readonly int _y;

    public TileViewModel(int x, int y, TileType type, double tileSize)
    {
        _x = x;
        _y = y;
        Type = type;
        Size = tileSize;
    }

    public double X => _x * Size;
    public double Y => _y * Size;

    public TileType Type { get; }

    public double Size { get; }
}
