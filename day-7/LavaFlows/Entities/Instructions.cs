namespace Octelys.AdventOfCode.LavaFlows.Entities;

public sealed class Instructions
(
    ICollection<Location> locations
)
{
    public IReadOnlyDictionary<string, Location> Locations { get; private set; } = locations.ToDictionary(l => l.Id);
}