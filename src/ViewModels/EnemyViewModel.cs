using Avalonia;
using TowerDefence.Models;

namespace TowerDefence.ViewModels;

public partial class EnemyViewModel : GameEntityViewModel {

    public EnemyModel EnemyModel {get; }

    public EnemyViewModel(EnemyModel enemyModel, Point location) : base(location) 
    {
        EnemyModel = enemyModel;

    }

    public void Tick() {
    }
}