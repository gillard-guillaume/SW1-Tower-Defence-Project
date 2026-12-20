using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using TowerDefence.Models.Enemies;
using TowerDefence.Models.Game;
using TowerDefence.Models.Map;
using TowerDefence.Models.Scores;
using TowerDefence.Models.Towers;
using TowerDefence.Models.Towers.Targeting;
using TowerDefence.ViewModels.Enemies;
using TowerDefence.ViewModels.Map;
using TowerDefence.ViewModels.Towers;

namespace TowerDefence.ViewModels.Game;

// partial: the toolkit generates the other half, with the commands
public partial class GameViewModel : ViewModelBase
{
    private readonly GameModel _game;
    private readonly IHighScoreStore _highScoreStore;
    private readonly double _tileSize;
    private TowerStats? _selectedTowerKind;
    private TowerViewModel? _selectedTower;
    private IReadOnlyList<HighScore> _highScores = [];
    private string _playerName = "";
    private bool _isScoreSaved;

    // Links each enemy of the game to its view model, to know which ones are new
    private readonly Dictionary<EnemyModel, EnemyViewModel> _enemyViewModels = [];

    // Links each tower of the game to its view model, to know which ones are new
    private readonly Dictionary<TowerModel, TowerViewModel> _towerViewModels = [];

    public GameViewModel(
        GameModel game,
        MapModel map,
        IReadOnlyList<TowerStats> towerKinds,
        IHighScoreStore highScoreStore,
        double tileSize
    )
    {
        _game = game;
        _highScoreStore = highScoreStore;
        _tileSize = tileSize;
        Tiles = CreateTiles(map, tileSize);
        BoardWidth = map.Width * tileSize;
        BoardHeight = map.Height * tileSize;
        TowerKinds = towerKinds;

        // += subscribes: OnStateChanged runs each time the game raises StateChanged
        _game.StateChanged += OnStateChanged;
    }

    // The map never changes: a plain list is enough, no need to notify the view
    public IReadOnlyList<TileViewModel> Tiles { get; }

    // Size of the board in pixels, so the view gives the canvas the right size
    public double BoardWidth { get; }
    public double BoardHeight { get; }

    // ObservableCollection tells the view when one is added or removed
    public ObservableCollection<EnemyViewModel> Enemies { get; } = [];
    public ObservableCollection<TowerViewModel> Towers { get; } = [];

    public int Gold => _game.Player.Gold;

    public int BaseHealth => _game.HomeBase.Health;

    public bool IsGameEnded => _game.State != GameState.Running;

    public string GameEndedMessage => (_game.State == GameState.Won) ? "You win!" : "Game over";

    // The kinds of towers the player can buy, shown as shop buttons
    public IReadOnlyList<TowerStats> TowerKinds { get; }

    // The kind the next click on a tile builds, null until the player picks one
    public TowerStats? SelectedTowerKind
    {
        get => _selectedTowerKind;
        private set => SetProperty(ref _selectedTowerKind, value);
    }

    // The tower the player clicked, the upgrade, sell and targeting buttons act on it
    public TowerViewModel? SelectedTower
    {
        get => _selectedTower;
        private set => SetProperty(ref _selectedTower, value);
    }

    // The targeting choices shown when a tower is selected, stateless so every tower can share them
    public IReadOnlyList<ITargetingStrategy> TargetingStrategies { get; } =
    [new MostAdvancedTargeting(), new ClosestTargeting(), new WeakestTargeting()];

    public IReadOnlyList<HighScore> HighScores
    {
        get => _highScores;
        private set => SetProperty(ref _highScores, value);
    }

    public string PlayerName
    {
        get => _playerName;
        set => SetProperty(ref _playerName, value);
    }

    // Hides the name form once the score is saved, so it is saved only once
    public bool IsScoreSaved
    {
        get => _isScoreSaved;
        private set => SetProperty(ref _isScoreSaved, value);
    }

    public double FreezeCooldownLeft => _game.FreezeCooldownLeft;

    public void Update(double deltaTime)
    {
        _game.Update(deltaTime);
        RemoveGoneEnemies();
        AddNewEnemies();
        RefreshEnemies();
        AddNewTowers();
        OnPropertyChanged(nameof(Gold));
        OnPropertyChanged(nameof(BaseHealth));
        OnPropertyChanged(nameof(FreezeCooldownLeft));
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

    // [RelayCommand] generates SelectTowerKindCommand, which the shop buttons call
    [RelayCommand]
    private void SelectTowerKind(TowerStats towerKind) => SelectedTowerKind = towerKind;

    // Builds the selected kind on the clicked tile, the game checks the tile and the gold
    [RelayCommand]
    private void BuildTower(TileViewModel tile)
    {
        // Clicking a tile closes the selected tower panel
        SelectedTower = null;

        if (SelectedTowerKind is null)
            return;

        // One build per shop click, so later clicks on tiles do not build by accident
        if (_game.TryBuildTower(SelectedTowerKind, new Position(tile.Column, tile.Row)))
            SelectedTowerKind = null;
    }

    [RelayCommand]
    private void SelectTower(TowerViewModel tower) => SelectedTower = tower;

    [RelayCommand]
    private void UpgradeSelectedTower()
    {
        if (SelectedTower is null)
            return;

        _game.TryUpgradeTower(ModelOf(SelectedTower));
        SelectedTower.Refresh();
    }

    [RelayCommand]
    private void SellSelectedTower()
    {
        if (SelectedTower is null)
            return;

        TowerModel tower = ModelOf(SelectedTower);
        _game.SellTower(tower);
        Towers.Remove(SelectedTower);
        _towerViewModels.Remove(tower);
        SelectedTower = null;
    }

    [RelayCommand]
    private void ChangeTargeting(ITargetingStrategy targetingStrategy)
    {
        if (SelectedTower is null)
            return;

        ModelOf(SelectedTower).ChangeTargeting(targetingStrategy);
        SelectedTower.Refresh();
    }

    [RelayCommand]
    private void CancelSelection()
    {
        SelectedTowerKind = null;
        SelectedTower = null;
    }

    private TowerModel ModelOf(TowerViewModel towerViewModel) =>
        _towerViewModels.Single(pair => pair.Value == towerViewModel).Key;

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

    // Saves this game score under the typed name, the table keeps the ten best
    [RelayCommand]
    private void SaveScore()
    {
        if (IsScoreSaved || string.IsNullOrWhiteSpace(PlayerName))
            return;

        var score = new HighScore(PlayerName.Trim(), _game.Score);
        HighScores = HighScoreTable.Add(_highScoreStore.Load(), score);
        _highScoreStore.Save(HighScores);
        IsScoreSaved = true;
    }

    [RelayCommand]
    private void CastFreeze()
    {
        _game.TryCastFreeze();
        OnPropertyChanged(nameof(FreezeCooldownLeft));
    }

    private void OnStateChanged(object? sender, GameState state)
    {
        HighScores = _highScoreStore.Load();
        OnPropertyChanged(nameof(FreezeCooldownLeft));
        OnPropertyChanged(nameof(IsGameEnded));
        OnPropertyChanged(nameof(GameEndedMessage));
    }
}
