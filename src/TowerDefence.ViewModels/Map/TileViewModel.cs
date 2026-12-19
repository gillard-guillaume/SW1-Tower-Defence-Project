using TowerDefence.Models.Map;

namespace TowerDefence.ViewModels.Map;

public class TileViewModel : ViewModelBase
{
    private readonly int _x;
    private readonly int _y;
    private readonly double _tileSize;

    public TileViewModel(int x, int y, TileType type, double tileSize)
    {
        _x = x;
        _y = y;
        _tileSize = tileSize;
        Type = type;
    }

    public double X => _x * _tileSize;

    public double Y => _y * _tileSize;

    public TileType Type { get; }
}
