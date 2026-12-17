using TowerDefence.Models;

namespace TowerDefence.ViewModels;

public class EnemyViewModel : GameEntityViewModel
{
    public EnemyModel EnemyModel { get; }

    public EnemyViewModel(EnemyModel enemyModel)
    {
        EnemyModel = enemyModel;
    }

    public void Tick() { }
}
