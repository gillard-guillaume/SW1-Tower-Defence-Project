using System;
using System.IO;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using TowerDefence.Models.Data;
using TowerDefence.ViewModels.Game;
using TowerDefence.Views;

namespace TowerDefence;

public partial class App : Application
{
    private const double TileSize = 48;
    private const string FirstLevel = "Level 1";
    private const string DefaultPlayerName = "JasonBourne";

    private GameTimer? _gameTimer;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            GameViewModel gameViewModel = CreateGameViewModel();

            // The window shows whatever its DataContext holds, here the game
            desktop.MainWindow = new MainWindowView { DataContext = gameViewModel };

            _gameTimer = new GameTimer(gameViewModel);
            _gameTimer.Start();
        }

        base.OnFrameworkInitializationCompleted();
    }

    // Reads the data files copied next to the app, then builds the first level
    private static GameViewModel CreateGameViewModel()
    {
        string folder = Path.Combine(AppContext.BaseDirectory, "GameData");

        var (map, game, towers) = GameLoader.Load(
            File.ReadAllText(Path.Combine(folder, "enemies.json")),
            File.ReadAllText(Path.Combine(folder, "maps.json")),
            File.ReadAllText(Path.Combine(folder, "waves.json")),
            File.ReadAllText(Path.Combine(folder, "levels.json")),
            File.ReadAllText(Path.Combine(folder, "towers.json")),
            FirstLevel,
            DefaultPlayerName
        );

        return new GameViewModel(game, map, towers, new JsonFileHighScoreStore(), TileSize);
    }
}
