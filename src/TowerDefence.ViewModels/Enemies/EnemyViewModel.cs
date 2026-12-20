using TowerDefence.Models.Enemies;

namespace TowerDefence.ViewModels.Enemies;

public class EnemyViewModel : ViewModelBase
{
    private readonly EnemyModel _enemy;
    private readonly double _tileSize;

    public EnemyViewModel(EnemyModel enemy, double tileSize)
    {
        _enemy = enemy;
        _tileSize = tileSize;
    }

    public double X => _enemy.Position.X * _tileSize;

    public double Y => _enemy.Position.Y * _tileSize;

    public int Health => _enemy.Health;

    public bool IsSlowed => _enemy.IsSlowed;

    public void Refresh()
    {
        OnPropertyChanged(nameof(X));
        OnPropertyChanged(nameof(Y));
        OnPropertyChanged(nameof(Health));
        OnPropertyChanged(nameof(IsSlowed));
    }
}
