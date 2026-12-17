using System.Collections.ObjectModel;

namespace TowerDefence.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    public int Width { get; } = 800;
    public int Height { get; } = 450;

    public ObservableCollection<GameEntityViewModel> GameEntities { get; } = new();
}
