using Avalonia;
using TowerDefence.Models;

namespace TowerDefence.ViewModels;

public partial class TowerViewModel : GameEntityViewModel {

    public TowerModel TowerModel {get;}

    public TowerViewModel(TowerModel towerModel, Point location) : base(location)
    {
        TowerModel = towerModel;
    }

    public void Tick() {
    }
}