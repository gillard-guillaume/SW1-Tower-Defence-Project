using TowerDefence.Models.Scores;

namespace TowerDefence.ViewModels.Tests.Helpers;

// Keeps the scores in a list instead of a file
public class SampleHighScoreStore : IHighScoreStore
{
    public IReadOnlyList<HighScore> Saved { get; private set; } = [];

    public IReadOnlyList<HighScore> Load() => Saved;

    public void Save(IReadOnlyList<HighScore> highScores) => Saved = highScores;
}
