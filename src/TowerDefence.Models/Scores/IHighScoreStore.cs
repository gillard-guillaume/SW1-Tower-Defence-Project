namespace TowerDefence.Models.Scores;

// Where the high scores are kept: a file on desktop, browser storage on the web, a list in tests
// An interface so the game saves scores without knowing how (dependency inversion)
public interface IHighScoreStore
{
    // The saved table, empty when nothing has been saved yet
    IReadOnlyList<HighScore> Load();

    // Replaces the saved table with this one
    void Save(IReadOnlyList<HighScore> highScores);
}