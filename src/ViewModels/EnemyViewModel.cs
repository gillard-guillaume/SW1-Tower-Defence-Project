using Avalonia;
using TowerDefence.Models;

namespace TowerDefence.ViewModels;

public class EnemyViewModel : GameEntityViewModel
{
    public EnemyModel EnemyModel { get; }

    public EnemyViewModel(EnemyModel enemyModel, Point location)
        : base(location)
    {
        EnemyModel = enemyModel;
    }

    public void Tick() { }
}
