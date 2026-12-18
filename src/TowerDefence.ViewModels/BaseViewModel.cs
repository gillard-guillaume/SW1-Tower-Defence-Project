using TowerDefence.Models.Game;

namespace TowerDefence.ViewModels;

public class BaseViewModel : GameEntityViewModel
{
    public HomeBaseModel BaseModel { get; }

    public BaseViewModel(HomeBaseModel baseModel)
    {
        BaseModel = baseModel;
    }

    public void Tick() { }
}
