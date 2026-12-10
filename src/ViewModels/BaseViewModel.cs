using Avalonia;
using TowerDefence.Models;

namespace TowerDefence.ViewModels;

public partial class BaseViewModel : GameEntityViewModel {

    public BaseModel BaseModel {get;}

    public BaseViewModel(BaseModel baseModel, Point location) : base(location)
    {
        BaseModel = baseModel;
    }

    public void Tick() {
    }
}