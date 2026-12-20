using TowerDefence.Models.Enemies;

namespace TowerDefence.Models.Spells;

// Player spell: almost stops every enemy on the map for a short time
public class FreezeSpell
{
    private const double SpeedFactor = 0.1;
    private const double Duration = 3;
    private const double Cooldown = 20;

    public double CooldownLeft { get; private set; }

    public bool TryCast(IReadOnlyList<EnemyModel> enemies)
    {
        if (CooldownLeft > 0)
            return false;

        // Reuses the slow, so an enemy's slow resistance also protects it from the spell
        foreach (EnemyModel enemy in enemies)
            enemy.SlowDown(SpeedFactor, Duration);

        CooldownLeft = Cooldown;
        return true;
    }

    // the cooldown stops at 0 instead of going negative
    public void Update(double deltaTime) => CooldownLeft = Math.Max(0, CooldownLeft - deltaTime);
}
