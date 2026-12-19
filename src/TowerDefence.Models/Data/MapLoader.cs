using TowerDefence.Models.Map;

namespace TowerDefence.Models.Data;

public static class MapLoader
{
    public static MapModel Parse(string text)
    {
        // One line of text per row of the map, \r\n (Windows) or \n (Linux) both work
        string[] rows = text.ReplaceLineEndings("\n")
            .Split('\n', StringSplitOptions.RemoveEmptyEntries);

        // Every row must have the same length, an empty text is not a map
        if (rows.Length == 0 || rows.Any(row => row.Length != rows[0].Length))
            throw new FormatException("The map must be a rectangle of letters");

        TileType[,] tiles = new TileType[rows[0].Length, rows.Length];
        for (int row = 0; row < rows.Length; row++)
        {
            for (int col = 0; col < rows[row].Length; col++)
                tiles[col, row] = ToTileType(rows[row][col]);
        }

        return new(tiles);
    }

    private static TileType ToTileType(char letter) =>
        letter switch
        {
            '.' => TileType.Buildable,
            '#' => TileType.Path,
            'S' => TileType.Spawn,
            'B' => TileType.HomeBase,
            _ => throw new FormatException($"Unknown map letter '{letter}'"),
        };
}
