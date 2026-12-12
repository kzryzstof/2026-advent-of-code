namespace Octelys.AdventOfCode.LavaFlows.Entities;

public readonly record struct OffsetFromCoordinates
(
    string FromId,
    Offset Offset
) : ICoordinates
{
    public bool References(string locationId)
    {
        return string.Equals(FromId, locationId, StringComparison.OrdinalIgnoreCase);
    }
    
    public void Resolve(Instructions instructions, Location location)
    {
        throw new NotImplementedException();
    }
}