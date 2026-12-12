using System.Diagnostics;

namespace Octelys.AdventOfCode.LavaFlows.Entities;

[DebuggerDisplay("{Id}")]
public sealed class Location
{
    private readonly IList<ICoordinates> _coordinates;

    public IReadOnlyList<ICoordinates> Coordinates => _coordinates.AsReadOnly();
    
    public bool IsKnown => Coordinates.Any(c => c is KnownCoordinates);
    
    public string Id { get; }
    
    public Location(string id, ICoordinates coordinates)
    {
        Id = id;
        _coordinates = [coordinates];
    }

    public bool References(string locationId)
    {
        return _coordinates.Any(c => c.References(locationId));
    }
    
    public void Add(ICoordinates coordinates)
    {
        _coordinates.Add(coordinates);
    }
    
    public override string ToString()
    {
        return Coordinates?.ToString() ?? "No Coordinates";
    }
}