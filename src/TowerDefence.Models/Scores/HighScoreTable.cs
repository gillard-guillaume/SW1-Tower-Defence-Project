namespace TowerDefence.Models.Scores;

// Keeps the best scores only, best first
public static class HighScoreTable
{
    private const int MaxLines = 10;

    // Returns a new table: the old one is left untouched
    public static IReadOnlyList<HighScore> Add(IReadOnlyList<HighScore> table, HighScore newScore) =>
        table
            .Append(newScore)
            .OrderByDescending(line => line.Score)
            .Take(MaxLines)
            .ToList();
}