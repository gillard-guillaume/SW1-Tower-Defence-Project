using TowerDefence.Models.Scores;

namespace TowerDefence.Models.Tests.Scores;

public class HighScoreTableTests
{
    [Fact]
    public void Add_FullTable_KeepsTheTenBestInOrder()
    {
        // Arrange: ten scores from 10 to 100
        var table = Enumerable.Range(1, 10).Select(i => new HighScore("JasonBourne", i * 10)).ToList();

        // Act: 55 enters the table, 10 falls out
        var result = HighScoreTable.Add(table, new HighScore("JasonBourne", 55));

        // Assert
        Assert.Equal(10, result.Count);
        Assert.Equal(100, result[0].Score);
        Assert.Contains(result, line => line.Score == 55);
        Assert.DoesNotContain(result, line => line.Score == 10);
    }
}