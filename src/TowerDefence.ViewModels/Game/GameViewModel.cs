using TowerDefence.Models.Game;
using TowerDefence.Models.Map;
using TowerDefence.ViewModels.Map;

namespace TowerDefence.ViewModels.Game;

public class GameViewModel : ViewModelBase
{
    public GameViewModel(GameModel game, MapModel map, double tileSize)
    {
        Tiles = CreateTiles(map, tileSize);
    }

    public IReadOnlyList<TileViewModel> Tiles { get; }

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
}