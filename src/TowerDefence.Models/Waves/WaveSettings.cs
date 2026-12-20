namespace TowerDefence.Models.Waves;

/// <summary>Settings of one wave, as written in the waves file</summary>
/// <param name="Name">Name describing the wave's content, used by levels to pick it, e.g. "runners-and-tank"</param>
/// <param name="SpawnGroups">The groups of enemies of the wave</param>
public record WaveSettings(string Name, IReadOnlyList<SpawnGroup> SpawnGroups);
