namespace TowerDefence.Models.Waves;

/// <summary>Settings of one wave, as written in the waves file</summary>
/// <param name="SpawnGroups">The groups of enemies of the wave</param>
public record WaveSettings(IReadOnlyList<SpawnGroup> SpawnGroups);
