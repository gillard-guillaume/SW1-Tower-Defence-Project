namespace TowerDefence.Models.Map;

/// <summary>A map as written in the maps file</summary>
/// <param name="Name">Name used by levels to pick this map, e.g. "valley"</param>
/// <param name="Tiles">One string per row: . buildable, # path, S spawn, B home base</param>
public record MapSettings(string Name, IReadOnlyList<string> Tiles);
