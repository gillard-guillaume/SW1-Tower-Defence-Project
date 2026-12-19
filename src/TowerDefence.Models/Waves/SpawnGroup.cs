namespace TowerDefence.Models.Waves;

// Record: the compiler generates the constructor and read-only properties
/// <summary>A group of identical enemies in a wave, starting at a given time and spawned at a fixed interval</summary>
/// <param name="Enemy">Name of the enemy to spawn, e.g. "tank"</param>
/// <param name="Count">How many enemies the group spawns</param>
/// <param name="SpawnInterval">Seconds between two enemies of the group</param>
/// <param name="StartTime">Seconds after the wave start when the group starts</param>
public record SpawnGroup(string Enemy, int Count, double SpawnInterval, double StartTime);
