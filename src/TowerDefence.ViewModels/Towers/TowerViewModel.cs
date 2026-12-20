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

    public string Name => _tower.Stats.Name;

    public int Level => _tower.Level;

    // Null at the last level: the view then shows no price
    public int? UpgradeCost => _tower.NextLevel?.Cost;

    public int SellValue => _tower.SellValue;

    public string TargetingStrategyName => _tower.TargetingStrategyName;

    public void Refresh()
    {
        OnPropertyChanged(nameof(Level));
        OnPropertyChanged(nameof(UpgradeCost));
        OnPropertyChanged(nameof(SellValue));
        OnPropertyChanged(nameof(TargetingStrategyName));
    }
}
