namespace Octelys.AdventOfCode.LavaFlows.Entities;

public sealed class Location
{
    public Coordinates? Coordinates { get; private set; }
    
    public bool IsResolved => Coordinates != null;
    
    public Location(Coordinates coordinates)
    {
        Coordinates = coordinates;
    }
    
    public Location()
    {
        Coordinates = null;
    }
    
    public void Resolve(Coordinates coordinates)
    {
        Coordinates = coordinates;
    }
    
    public override string ToString()
    {
        return Coordinates?.ToString() ?? "No Coordinates";
    }
}