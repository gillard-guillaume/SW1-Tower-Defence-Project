namespace TowerDefence.Models.Map;

public class MapModel
{
    private readonly TileType[,] _tiles;

    public MapModel(TileType[,] tiles)
    {
        _tiles = tiles;
        Spawn = FindTilePosition(TileType.Spawn);
        HomeBase = FindTilePosition(TileType.HomeBase);
        GroundRoute = FollowPath();
    }

    public Position Spawn { get; }

    public Position HomeBase { get; }

    public IReadOnlyList<Position> GroundRoute { get; }

    public TileType GetTileAt(int x, int y) => _tiles[x, y];

    // Throws an exception if the map has no tile of this type
    private Position FindTilePosition(TileType type)
    {
        for (int x = 0; x < _tiles.GetLength(0); x++)
        {
            for (int y = 0; y < _tiles.GetLength(1); y++)
            {
                if (_tiles[x, y] == type)
                    return new Position(x, y);
            }
        }

        throw new ArgumentException($"The map has no {type} tile");
    }

    // Starts on the spawn and steps from tile to tile along the path until the base
    private List<Position> FollowPath()
    {
        List<Position> route = [Spawn];
        Position previous = Spawn;
        Position current = Spawn;

        while (current != HomeBase)
        {
            Position next = FindNextTile(current, previous);
            route.Add(next);
            previous = current;
            current = next;
        }

        return route;
    }

    // Picks the next path tile around the current one, skipping the tile we just left
    // Throws an exception if the path stops before reaching the base
    private Position FindNextTile(Position current, Position previous)
    {
        foreach (Position neighbour in GetNeighbours(current))
        {
            if (neighbour != previous && IsWalkable(neighbour))
                return neighbour;
        }

        throw new ArgumentException($"The path is broken after {current}");
    }

    private IEnumerable<Position> GetNeighbours(Position tile) =>
        new Position[]
        {
            new(tile.X + 1, tile.Y),
            new(tile.X, tile.Y + 1),
            new(tile.X - 1, tile.Y),
            new(tile.X, tile.Y - 1),
        }.Where(IsOnMap);

    private bool IsOnMap(Position tile) =>
        tile.X >= 0 && tile.X < _tiles.GetLength(0) && tile.Y >= 0 && tile.Y < _tiles.GetLength(1);

    private bool IsWalkable(Position tile) =>
        GetTileAt((int)tile.X, (int)tile.Y) is TileType.Path or TileType.HomeBase;
}
