using TowerDefence.Models.Towers;

namespace TowerDefence.ViewModels.Towers;

public class TowerViewModel : ViewModelBase
{
    private readonly TowerModel _tower;
    private readonly double _tileSize;

    public TowerViewModel(TowerModel tower, double tileSize)
    {
        _tower = tower;
        _tileSize = tileSize;
    }

    public double X => _tower.Position.X * _tileSize;

    public double Y => _tower.Position.Y * _tileSize;
    public int Level => _tower.Level;

    // The view reads the level again after an upgrade
    public void Refresh() => OnPropertyChanged(nameof(Level));
}
