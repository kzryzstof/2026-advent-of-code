namespace Octelys.AdventOfCode.LavaFlows.Entities;

public readonly record struct BetweenCoordinates
(
    string FromId,
    string ToId
) : ICoordinates
{
    public bool References(string locationId)
    {
        return string.Equals(FromId, locationId, StringComparison.OrdinalIgnoreCase)
               || string.Equals(ToId, locationId, StringComparison.OrdinalIgnoreCase);
    }
    
    public void Resolve(Instructions instructions, Location location)
    {
        throw new NotImplementedException();
    }
}