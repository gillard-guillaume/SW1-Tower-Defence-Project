using TowerDefence.Models;

namespace TowerDefence.ViewModels;

public class BaseViewModel : GameEntityViewModel
{
    public BaseModel BaseModel { get; }

    public BaseViewModel(BaseModel baseModel)
    {
        BaseModel = baseModel;
    }

    public void Tick() { }
}
