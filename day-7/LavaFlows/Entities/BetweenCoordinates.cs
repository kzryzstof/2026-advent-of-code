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
    
    public ICoordinates? Resolve(Instructions instructions, int depth = 0)
    {
        Console.WriteLine($"{new string(' ', depth)} Resolving coordinates between location {FromId} and {ToId}");
        
        KnownCoordinates? fromCoordinates;
        KnownCoordinates? toCoordinates;

        if (!instructions.Locations.TryGetValue(FromId, out Location? fromLocation))
        {
            Console.WriteLine($"{new string(' ', depth)} Could not find location {FromId}");
            return null;
        }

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

        if (!instructions.Locations.TryGetValue(ToId, out Location? toLocation))
        {
            Console.WriteLine($"{new string(' ', depth)} Could not find location {ToId}");
            return null;
        }

        if (!toLocation.IsKnown)
        {
            toCoordinates = toLocation.Resolve(instructions, depth + 1);
        }
        else
        {
            toCoordinates = toLocation.KnownCoordinates;
        }

        if (toCoordinates is null)
        {
            Console.WriteLine($"{new string(' ', depth)} Could not resolve coordinates for location {ToId}");
            return null;
        }
        
        var knownCoordinates = new KnownCoordinates(
            fromCoordinates.Value.X + (int)((toCoordinates.Value.X - fromCoordinates.Value.X) / 2d),
            fromCoordinates.Value.Y + (int)((toCoordinates.Value.Y - fromCoordinates.Value.Y) / 2d));
        
        Console.WriteLine($"{new string(' ', depth)} Resolved coordinates between location {FromId} and {ToId} to {knownCoordinates}");
        
        return knownCoordinates;
    }
    
    public override string ToString()
    {
        return $"Between {FromId} and {ToId}";
    }
}