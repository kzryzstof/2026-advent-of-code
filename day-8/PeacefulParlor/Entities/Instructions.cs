namespace Octelys.AdventOfCode.PeacefulParlor.Entities;

public sealed class Instructions
{
    public Dictionary<LocationId, Location> ByLocationId { get; private set; }
    
    public Instructions(ICollection<IInstruction> items)
    {
        ByLocationId = items
            .GroupBy(i => i.LocationId)
            .OrderBy(g => g.Key.ToString(), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => new Location(g.Key, [.. g]));
        
        foreach (var id in items.SelectMany(item => item.Requires).Distinct())
        {
            ByLocationId.TryAdd(id, new Location(id, []));
        }
    }
}