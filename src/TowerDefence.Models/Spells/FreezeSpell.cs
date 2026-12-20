using TowerDefence.Models.Enemies;

namespace TowerDefence.Models.Spells;

// Player spell: almost stops every enemy on the map for a short time
public class FreezeSpell
{
    private const double SpeedFactor = 0.1;
    private const double Duration = 3;

    public bool TryCast(IReadOnlyList<EnemyModel> enemies)
    {
        // Reuses the slow, so an enemy's slow resistance also protects it from the spell
        foreach (EnemyModel enemy in enemies)
            enemy.SlowDown(SpeedFactor, Duration);

        return true;
    }
}