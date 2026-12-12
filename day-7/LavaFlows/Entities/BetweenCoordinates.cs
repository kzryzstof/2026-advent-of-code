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
    
    public ICoordinates Resolve(Instructions instructions)
    {
        var fromLocation = instructions.Locations[FromId];

        if (!fromLocation.IsKnown)
        {
            fromLocation.Resolve(instructions);
        }
        
        var toLocation = instructions.Locations[ToId];

        if (!toLocation.IsKnown)
        {
            toLocation.Resolve(instructions);
        }

        var fromCoordinates = fromLocation.KnownCoordinates;
        var toCoordinates = toLocation.KnownCoordinates;

        /*
        
        Z is between X and Y means that location Z is exactly halfway between locations X and Y.
        (So, if X were at 123,456 and Y were at 121,464, then Z would be at 122,460.)
        */
        
        return new KnownCoordinates(
            fromCoordinates.X + (int)((toCoordinates.X - fromCoordinates.X) / 2d),
            fromCoordinates.Y + (int)((toCoordinates.Y - fromCoordinates.Y) / 2d));
    }
}