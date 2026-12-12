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
    
    public ICoordinates? Resolve(Instructions instructions, int depth = 0)
    {
        Console.WriteLine($"{new string(' ', depth)} Resolving coordinates offset from location {FromId} by {Offset}");

        if (!instructions.Locations.ContainsKey(FromId))
        {
            return null;
        }

        KnownCoordinates? fromCoordinates;
        
        Location fromLocation = instructions.Locations[FromId];

        if (!fromLocation.IsKnown)
        {
            fromCoordinates = fromLocation.Resolve(instructions, depth + 1);
        }
        else
        {
            fromCoordinates = fromLocation.KnownCoordinates;
        }

        if (fromCoordinates is null)
        {
            Console.WriteLine($"{new string(' ', depth)} Could not resolve coordinates for location {FromId}");
            return null;
        }
        
        var knownCoordinates = new KnownCoordinates(fromCoordinates.Value.X + Offset.X, fromCoordinates.Value.Y + Offset.Y);
        
        Console.WriteLine($"{new string(' ', depth)} Resolved coordinates offset from location {FromId} by {Offset} to [{knownCoordinates.X},{knownCoordinates.Y}]");

        return knownCoordinates;
    }
    
    public override string ToString()
    {
        return $"Offset from {FromId} by {Offset}";
    }
}