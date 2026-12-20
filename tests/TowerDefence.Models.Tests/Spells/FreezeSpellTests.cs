using TowerDefence.Models.Spells;
using TowerDefence.Models.Tests.Helpers;

namespace TowerDefence.Models.Tests.Spells;

public class FreezeSpellTests
{
    [Fact]
    public void TryCast_Ready_SlowsEveryEnemy()
    {
        // Arrange: two enemies with speed 1
        var spell = new FreezeSpell();
        var first = SampleEnemies.At(x: 0);
        var second = SampleEnemies.At(x: 2);

        // Act: cast, then one second of movement
        bool cast = spell.TryCast([first, second]);
        first.Move(1);
        second.Move(1);

        // Assert: both moved a tenth of a tile instead of a whole tile
        Assert.True(cast);
        Assert.Equal(0.1, first.Position.X, precision: 5);
        Assert.Equal(2.1, second.Position.X, precision: 5);
    }

    [Fact]
    public void TryCast_JustCast_RefusesUntilCooledDown()
    {
        // Arrange: the spell was just cast
        var spell = new FreezeSpell();
        spell.TryCast([]);

        // Act + Assert: refused right away, accepted once the cooldown is over
        Assert.False(spell.TryCast([]));
        spell.Update(20);
        Assert.True(spell.TryCast([]));
    }

    [Fact]
    public void TryCastFreeze_EnemyInGame_SlowsItAndStartsTheCooldown()
    {
        // Arrange: an enemy with speed 1
        var game = SampleGames.Create();
        var enemy = SampleEnemies.At(x: 0);
        game.AddEnemy(enemy);

        // Act: cast, then one second of game
        bool cast = game.TryCastFreeze();
        game.Update(1);

        // Assert: the enemy moved a tenth of a tile, and 19 of the 20 seconds of cooldown are left
        Assert.True(cast);
        Assert.Equal(0.1, enemy.Position.X, precision: 5);
        Assert.Equal(19, game.FreezeCooldownLeft, precision: 5);
    }
}
