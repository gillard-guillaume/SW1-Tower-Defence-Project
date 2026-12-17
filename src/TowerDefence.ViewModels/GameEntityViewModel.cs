using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;

namespace TowerDefence.ViewModels;

public abstract partial class GameEntityViewModel : ViewModelBase
{
    [ObservableProperty]
    private Point _location;

    protected GameEntityViewModel(Point location)
    {
        Location = location;
    }
}