using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using TowerDefence.ViewModels.Game;

namespace TowerDefence.Views.Game;

public partial class GameView : UserControl
{
    public GameView()
    {
        InitializeComponent();

        // Tunnel: we see the click before the tile and tower buttons do
        AddHandler(PointerPressedEvent, OnPointerPressed, RoutingStrategies.Tunnel);
    }

    // A right click anywhere cancels the current selection
    private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (
            e.GetCurrentPoint(this).Properties.IsRightButtonPressed
            && DataContext is GameViewModel game
        )
            game.CancelSelectionCommand.Execute(null);
    }
}
