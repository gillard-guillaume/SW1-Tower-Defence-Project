using TowerDefence.Models.Towers;

namespace TowerDefence.ViewModels;

public class TowerViewModel : GameEntityViewModel
{
    public TowerModel TowerModel { get; }

    public TowerViewModel(TowerModel towerModel)
    {
        TowerModel = towerModel;
    }

    public void Tick() { }
}
