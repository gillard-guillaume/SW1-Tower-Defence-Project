using System.Collections.ObjectModel;

namespace TowerDefence.ViewModels;

public class MainWindowViewModel : GameLoop
{
    public int Width { get; } = 800;
    public int Height { get; } = 450;

    public ObservableCollection<GameEntityViewModel> GameEntities { get; } = new();

    public MainWindowViewModel() { }

    protected override void Tick() { }
}
