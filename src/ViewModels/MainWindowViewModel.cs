using Avalonia;
using Avalonia.Input;
using System.Collections.ObjectModel;

namespace TowerDefence.ViewModels;

public partial class MainWindowViewModel : GameLoop
{
    public int Width { get; } = 800;
    public int Height { get; } = 450;

    public ObservableCollection<GameEntityViewModel> GameEntities { get; } = new();

    public MainWindowViewModel() {

    }

    protected override void Tick()
    {

    }
}
