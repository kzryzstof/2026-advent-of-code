using System.Diagnostics;

namespace Octelys.AdventOfCode.PeacefulParlor.Entities;

[DebuggerDisplay("{LocationId}")]
public sealed class Location
{
    private readonly IList<IInstruction> _instructions;

    public Location(
        LocationId locationId,
        IEnumerable<IInstruction> instructions)
    {
        _instructions = [.. instructions];
        LocationId = locationId;
    }
    
    public Location(
        LocationId locationId,
        IInstruction instruction)
    {
        _instructions = [instruction];
        LocationId = locationId;
    }

    public IReadOnlyList<IInstruction> Instructions => _instructions.AsReadOnly();
    
    public bool IsKnown => Instructions.Any(c => c is KnownInstruction);
    
    public KnownInstruction KnownInstruction => (KnownInstruction)Instructions.Single(c => c is KnownInstruction);

    public LocationId LocationId { get; }

    public bool References(LocationId locationLocationId)
    {
        return _instructions.Any(c => c.References(locationLocationId));
    }

    public bool References(IInstruction instruction)
    {
        return _instructions.Any(c => c.References(instruction));
    }
    
    public void Add(IInstruction instruction, Instructions instructions)
    {
        _instructions.Add(instruction);
    }
    
    public override string ToString()
    {
        return Instructions?.ToString() ?? "No Coordinates";
    }

    public KnownInstruction? Resolve(Stack<LocationId> queriedLocations, HashSet<LocationId> deadEnds, Instructions instructions)
    {
        if (deadEnds.Contains(LocationId))
        {
            //Console.WriteLine($"Location {Id} is a dead end");
            return null;
        }
        
        if (queriedLocations.Contains(LocationId))
        {
            //Console.WriteLine($"Circular reference detected for location {Id}");
            return null;
        }
        
        queriedLocations.Push(LocationId);
        
        try
        {
            Console.WriteLine($"[{string.Join(" > ", queriedLocations)}] Detection coordinates of location ({Instructions.Count} coordinates)");
        
            if (IsKnown)
            {
                return (KnownInstruction)Instructions.First(c => c is KnownInstruction);
            }
        
            foreach (IInstruction instruction in Instructions)
            {
                Console.WriteLine($" [{LocationId}] {instruction}");

                IInstruction? knownCoordinates = instruction.Resolve(instructions);
        
                if (knownCoordinates is KnownInstruction newKnownInstruction)
                {
                    return newKnownInstruction;
                }
            }
        
            deadEnds.Add(LocationId);
            return null;
        }
        finally
        {
            queriedLocations.Pop();
        }
    }

    public (bool, string, string) ClearAlias(ICollection<Location> locations)
    {
        if (_instructions.Count <= 1)
        {
            return (false, string.Empty, string.Empty);
        }
        
        var betweenCoordinatesCandidates = _instructions
            .OfType<BetweenInstruction>()
            .ToList();

        if (betweenCoordinatesCandidates.Count <= 1)
        {
            return (false, string.Empty, string.Empty);
        }
        
        List<LocationId> allIds = [
            betweenCoordinatesCandidates[0].FromLocationId,
            betweenCoordinatesCandidates[0].ToLocationId,
            betweenCoordinatesCandidates[1].FromLocationId,
            betweenCoordinatesCandidates[1].ToLocationId,
        ];
                    
        var duplicated = allIds
            .GroupBy(id => id)
            .FirstOrDefault(g => g.Count() > 1);

        if (duplicated is null)
        {
            return (false, string.Empty, string.Empty);
        }

        var uniqueIds = allIds
                .Distinct()
                .Where(id => id != duplicated.Key)
                .ToList();

        if (uniqueIds.Count != 2)
        {
            return (false, string.Empty, string.Empty);
        }

        Location? firstLocation = locations.FirstOrDefault(l => l.LocationId == uniqueIds[0]);
        
        if (firstLocation is not null && firstLocation.IsKnown)
        {
            _instructions.RemoveAt(1);
            return (true, uniqueIds[1].ToString(), uniqueIds[0].ToString());
        }

        _instructions.RemoveAt(0);
        return (true, uniqueIds[0].ToString(), uniqueIds[1].ToString());
    }

    public void RemoveUnreachableCoordinates(HashSet<LocationId> unknownLocations)
    {
        if(LocationId == new LocationId("GQVHB"))
        {}
        
        foreach(IInstruction coordinates in _instructions.ToList())
        {
            if (coordinates.Requires.Any(unknownLocations.Contains))
            {
                _instructions.Remove(coordinates);
            }
        }
    }
}