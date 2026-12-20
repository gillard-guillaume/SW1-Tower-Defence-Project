using System.Collections.ObjectModel;
using TowerDefence.Models.Enemies;
using TowerDefence.Models.Game;
using TowerDefence.Models.Map;
using TowerDefence.Models.Towers;
using TowerDefence.ViewModels.Enemies;
using TowerDefence.ViewModels.Map;
using TowerDefence.ViewModels.Towers;

namespace TowerDefence.ViewModels.Game;

public class GameViewModel : ViewModelBase
{
    private readonly GameModel _game;
    private readonly double _tileSize;

    // Links each enemy of the game to its view model, to know which ones are new
    private readonly Dictionary<EnemyModel, EnemyViewModel> _enemyViewModels = [];

    // Links each tower of the game to its view model, to know which ones are new
    private readonly Dictionary<TowerModel, TowerViewModel> _towerViewModels = [];

    public GameViewModel(GameModel game, MapModel map, double tileSize)
    {
        _game = game;
        _tileSize = tileSize;
        Tiles = CreateTiles(map, tileSize);
        BoardWidth = map.Width * tileSize;
        BoardHeight = map.Height * tileSize;

        // += subscribes: OnStateChanged runs each time the game raises StateChanged
        _game.StateChanged += OnStateChanged;
    }

    public IReadOnlyList<TileViewModel> Tiles { get; }

    // Size of the board in pixels
    public double BoardWidth { get; }
    public double BoardHeight { get; }

    // ObservableCollection tells the view when one is added or removed
    public ObservableCollection<EnemyViewModel> Enemies { get; } = [];
    public ObservableCollection<TowerViewModel> Towers { get; } = [];

    public int Gold => _game.Player.Gold;

    public int BaseHealth => _game.HomeBase.Health;

    public bool IsGameEnded => _game.State != GameState.Running;

    public string GameEndedMessage => (_game.State == GameState.Won) ? "You win!" : "Game over";

    public void Update(double deltaTime)
    {
        _game.Update(deltaTime);
        RemoveGoneEnemies();
        AddNewEnemies();
        RefreshEnemies();
        AddNewTowers();
        OnPropertyChanged(nameof(Gold));
        OnPropertyChanged(nameof(BaseHealth));
    }

    // One tile view model per square, read from the map
    private static List<TileViewModel> CreateTiles(MapModel map, double tileSize)
    {
        List<TileViewModel> tiles = [];

        for (int x = 0; x < map.Width; x++)
        {
            for (int y = 0; y < map.Height; y++)
                tiles.Add(new TileViewModel(x, y, map.GetTileAt(x, y), tileSize));
        }

        return tiles;
    }

    private void RemoveGoneEnemies()
    {
        // the dictionary cannot be changed while we loop over it
        var goneEnemies = _enemyViewModels.Keys.Except(_game.Enemies).ToList();

        foreach (var enemy in goneEnemies)
        {
            Enemies.Remove(_enemyViewModels[enemy]);
            _enemyViewModels.Remove(enemy);
        }
    }

    private void AddNewEnemies()
    {
        foreach (var enemy in _game.Enemies)
        {
            if (_enemyViewModels.ContainsKey(enemy))
                continue;

            var enemyViewModel = new EnemyViewModel(enemy, _tileSize);
            _enemyViewModels.Add(enemy, enemyViewModel);
            Enemies.Add(enemyViewModel);
        }
    }

    // Tells the view to read every enemy's position and health again
    private void RefreshEnemies()
    {
        foreach (var enemyViewModel in Enemies)
            enemyViewModel.Refresh();
    }

    // Towers built since the last tick get their view model
    private void AddNewTowers()
    {
        foreach (var tower in _game.Towers)
        {
            if (_towerViewModels.ContainsKey(tower))
                continue;

            var towerViewModel = new TowerViewModel(tower, _tileSize);
            _towerViewModels.Add(tower, towerViewModel);
            Towers.Add(towerViewModel);
        }
    }

    private void OnStateChanged(object? sender, GameState state)
    {
        OnPropertyChanged(nameof(IsGameEnded));
        OnPropertyChanged(nameof(GameEndedMessage));
    }
}
