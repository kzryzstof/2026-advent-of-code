using System.Text.RegularExpressions;
using Octelys.AdventOfCode.LavaFlows.Entities;

namespace Octelys.AdventOfCode.LavaFlows.IO;

public static class InstructionsReader
{
    //  All the known coordinates instructions.
    private static readonly Regex KnownCoordinatesRegex = new(@"(?<id>\w+) is at (?<x>[-+]?\d+),(?<y>[-+]?\d+)", RegexOptions.Compiled);
    private static readonly Regex CoordinatesBetweenRegex = new(@"(?<id>\w+) is between (?<from>\w+) and (?<to>\w+)", RegexOptions.Compiled);
    private static readonly Regex OffsetCoordinatesRegex = new(@"(?<id>\w+) is (?<x>[-+]?\d+),(?<y>[-+]?\d+) from (?<from>\w+)", RegexOptions.Compiled);
    
    public static async Task<Instructions> ReadAsync(Stream fileStream)
    {
        using var reader = new StreamReader(fileStream);

        List<Location> allLocations = [];

        do
        {
            var line = await reader.ReadLineAsync();

            if (string.IsNullOrWhiteSpace(line))
            {
                return new Instructions(allLocations);
            }

            Match knownMatch = KnownCoordinatesRegex.Match(line);

            if (knownMatch.Success)
            {
                ParseKnownCoordinates(knownMatch, allLocations);
                continue;
            }
            
            Match betweenMatch = CoordinatesBetweenRegex.Match(line);

            if (betweenMatch.Success)
            {
                ParseBetweenCoordinates(betweenMatch, allLocations);
                continue;
            }
            
            Match offsetMatch = OffsetCoordinatesRegex.Match(line);
            
            if (offsetMatch.Success)
            {
                ParseOffsetCoordinates(offsetMatch, allLocations);
                continue;
            }
            
            throw new InvalidOperationException("Cannot parse line: " + line);

        } while (true);
    }

    private static void ParseOffsetCoordinates(Match offsetMatch, List<Location> allLocations)
    {
        var id = offsetMatch.Groups["id"].Value;
        var x = long.Parse(offsetMatch.Groups["x"].Value);
        var y = long.Parse(offsetMatch.Groups["y"].Value);
        var fromId = offsetMatch.Groups["from"].Value;
        
        AddLocation(allLocations, id, new OffsetFromCoordinates(fromId, new Offset(x, y)));
    }

    private static void ParseBetweenCoordinates(Match betweenMatch, List<Location> allLocations)
    {
        var id = betweenMatch.Groups["id"].Value;
        var fromId = betweenMatch.Groups["from"].Value;
        var toId = betweenMatch.Groups["to"].Value;

        AddLocation(allLocations, id, new BetweenCoordinates(fromId, toId));
    }

    private static void ParseKnownCoordinates(Match knownMatch, List<Location> allLocations)
    {
        var id = knownMatch.Groups["id"].Value;
        var x = long.Parse(knownMatch.Groups["x"].Value);
        var y = long.Parse(knownMatch.Groups["y"].Value);

        AddLocation(allLocations, id, new KnownCoordinates(x, y));
    }
    
    private static void AddLocation(List<Location> allLocations, string id, ICoordinates coordinates)
    {
        Location? existingLocation = allLocations.FirstOrDefault(l => string.Equals(l.Id, id, StringComparison.OrdinalIgnoreCase));
        
        if (existingLocation != null)
        {
            existingLocation.Add(coordinates);
            return;
        }

        var location = new Location(id, coordinates);
        allLocations.Add(location);
    }
}