namespace Octelys.AdventOfCode.LavaFlows.Entities;

public sealed class Location
{
    public ICoordinates Coordinates { get; private set; }
    
    public bool IsKnown => Coordinates is KnownCoordinates;
    
    public string Id { get; }
    
    public Location(string id, ICoordinates coordinates) : this(id)
    {
        Coordinates = coordinates;
    }
    
    public Location(string id)
    {
        Id = id;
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