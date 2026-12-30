using System.Text.RegularExpressions;
using Octelys.AdventOfCode.PeacefulParlor.Entities;

namespace Octelys.AdventOfCode.PeacefulParlor.IO;

public static class InstructionsReader
{
    //  All the known coordinates instructions.
    private static readonly Regex KnownLocationRegex = new(@"(?<id>\w+) is at (?<x>[-+]?\d+),(?<y>[-+]?\d+)", RegexOptions.Compiled);
    private static readonly Regex BetweenLocationsRegex = new(@"(?<id>\w+) is between (?<from>\w+) and (?<to>\w+)", RegexOptions.Compiled);
    private static readonly Regex OffsetLocationRegex = new(@"(?<id>\w+) is (?<x>[-+]?\d+),(?<y>[-+]?\d+) from (?<from>\w+)", RegexOptions.Compiled);
    private static readonly Dictionary<string, LocationId> KnownIds = new();
    
    public static async Task<IReadOnlyCollection<IInstruction>> ReadAsync(Stream fileStream)
    {
        using var reader = new StreamReader(fileStream);

        List<IInstruction> allinstructions = [];
        uint lineNumber = 0;

        do
        {
            var line = await reader.ReadLineAsync();

            if (string.IsNullOrWhiteSpace(line))
            {
                return allinstructions;
            }

            lineNumber++;

            Match knownMatch = KnownLocationRegex.Match(line);

            if (knownMatch.Success)
            {
                allinstructions.Add(ParseKnownCoordinates(lineNumber, knownMatch));
                continue;
            }
            
            Match betweenMatch = BetweenLocationsRegex.Match(line);

            if (betweenMatch.Success)
            {
                allinstructions.Add(ParseBetweenCoordinates(lineNumber, betweenMatch));
                continue;
            }
            
            Match offsetMatch = OffsetLocationRegex.Match(line);
            
            if (offsetMatch.Success)
            {
                allinstructions.Add(ParseOffsetCoordinates(lineNumber, offsetMatch));
                //allinstructions.Add(ParseOppositeOffsetCoordinates(lineNumber, offsetMatch));
                continue;
            }
            
            throw new InvalidOperationException("Cannot parse line: " + line);

        } while (true);
    }

    private static OffsetFromInstruction ParseOffsetCoordinates(uint lineNumber, Match offsetMatch)
    {
        LocationId locationId = GetOrAdd(offsetMatch.Groups["id"].Value);
        var x = long.Parse(offsetMatch.Groups["x"].Value);
        var y = long.Parse(offsetMatch.Groups["y"].Value);
        LocationId fromLocationId = GetOrAdd(offsetMatch.Groups["from"].Value);
        
        return new OffsetFromInstruction(lineNumber, locationId, fromLocationId, new Offset(x, y));
        
        //  Include the opposite offset for the "from" location, so that it can be resolved as well.
        //  AddLocation(allLocations, fromId, new OffsetFromCoordinates(fromId, id, new Offset(-x, -y)));
    }
    
    private static OffsetFromInstruction ParseOppositeOffsetCoordinates(uint lineNumber, Match offsetMatch)
    {
        LocationId locationId = GetOrAdd(offsetMatch.Groups["id"].Value);
        var x = long.Parse(offsetMatch.Groups["x"].Value);
        var y = long.Parse(offsetMatch.Groups["y"].Value);
        LocationId fromLocationId = GetOrAdd(offsetMatch.Groups["from"].Value);
        
        return new OffsetFromInstruction(lineNumber, fromLocationId, locationId, new Offset(-x, -y));
        
        //  Include the opposite offset for the "from" location, so that it can be resolved as well.
        //  AddLocation(allLocations, fromId, new OffsetFromCoordinates(fromId, id, new Offset(-x, -y)));
    }

    private static BetweenInstruction ParseBetweenCoordinates(uint lineNumber, Match betweenMatch)
    {
        LocationId locationId = GetOrAdd(betweenMatch.Groups["id"].Value);
        LocationId fromLocationId = GetOrAdd(betweenMatch.Groups["from"].Value);
        LocationId toLocationId = GetOrAdd(betweenMatch.Groups["to"].Value);

        return new BetweenInstruction(lineNumber, locationId, fromLocationId, toLocationId);

        //  -> Not needed for now.
        //  AddLocation(allLocations, fromId, new ReflectedCoordinates(fromId, id, toId));
        //  AddLocation(allLocations, toId, new ReflectedCoordinates(toId, fromId, id));
    }

    private static KnownInstruction ParseKnownCoordinates(uint lineNumber, Match knownMatch)
    {
        LocationId locationId = GetOrAdd(knownMatch.Groups["id"].Value);
        var x = long.Parse(knownMatch.Groups["x"].Value);
        var y = long.Parse(knownMatch.Groups["y"].Value);

        return new KnownInstruction(lineNumber, locationId, x, y);
    }

    private static LocationId GetOrAdd(string id)
    {
        if (KnownIds.TryGetValue(id, out LocationId? knownId))
        {
            return knownId;
        }

        var newId = new LocationId(id);
        KnownIds.Add(id, newId);

        return newId;
    }
}