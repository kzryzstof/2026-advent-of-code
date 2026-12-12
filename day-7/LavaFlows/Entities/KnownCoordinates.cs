namespace Octelys.AdventOfCode.LavaFlows.Entities;

public readonly record struct KnownCoordinates
(
    long X,
    long Y
) : ICoordinates
{
    public bool References(string locationId)
    {
        return false;
    }
    
    public void Resolve(Instructions instructions, Location location)
    {
        throw new NotImplementedException();
    }
}
