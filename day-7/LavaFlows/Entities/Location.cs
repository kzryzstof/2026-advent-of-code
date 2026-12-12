using System.Diagnostics;

namespace Octelys.AdventOfCode.LavaFlows.Entities;

[DebuggerDisplay("{Id}")]
public sealed class Location
{
    public ICoordinates Coordinates { get; private set; }
    
    public bool IsKnown => Coordinates is KnownCoordinates;
    
    public string Id { get; }
    
    public Location(string id, ICoordinates coordinates)
    {
        Id = id;
        Coordinates = coordinates;
    }

    public bool References(string locationId)
    {
        return Coordinates.References(locationId);
    }
    
    public void Resolve(KnownCoordinates knownCoordinates)
    {
        Coordinates = knownCoordinates;
    }
    
    public override string ToString()
    {
        return Coordinates?.ToString() ?? "No Coordinates";
    }
}