namespace TowerDefence.Models.Scores;

/// <summary>One line of the high score table</summary>
/// <param name="PlayerName">Name of the player who made the score</param>
/// <param name="Score">Points of the game, see GameModel.Score</param>
public record HighScore(string PlayerName, int Score);