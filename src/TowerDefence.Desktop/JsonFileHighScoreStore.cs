using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using TowerDefence.Models.Scores;

namespace TowerDefence;

// Keeps the high scores in the user's folder, not next to the program which may be read-only
public class JsonFileHighScoreStore : IHighScoreStore
{
    private readonly string _filePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "TowerDefence",
        "highscores.json"
    );

    // No file yet on the first game: an empty table
    public IReadOnlyList<HighScore> Load() =>
        File.Exists(_filePath)
            ? JsonSerializer.Deserialize<List<HighScore>>(File.ReadAllText(_filePath)) ?? []
            : [];

    public void Save(IReadOnlyList<HighScore> highScores)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        File.WriteAllText(_filePath, JsonSerializer.Serialize(highScores));
    }
}
