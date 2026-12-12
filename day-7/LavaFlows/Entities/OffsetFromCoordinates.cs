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
    
    public ICoordinates Resolve(Instructions instructions)
    {
        var fromLocation = instructions.Locations[FromId];

        if (!fromLocation.IsKnown)
        {
            fromLocation.Resolve(instructions);
        }

        var knownCoordinates = fromLocation.KnownCoordinates;
        
        return new KnownCoordinates(knownCoordinates.X + Offset.X, knownCoordinates.Y + Offset.Y);
    }
}