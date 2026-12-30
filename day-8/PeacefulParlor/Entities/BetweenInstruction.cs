using System.Diagnostics;
using Octelys.AdventOfCode.PeacefulParlor.Extensions;

namespace Octelys.AdventOfCode.PeacefulParlor.Entities;

[DebuggerDisplay("[{LineNumber}] Between {FromLocationId} and {ToLocationId}")]
public sealed class BetweenInstruction : IInstruction
{
    public uint LineNumber { get; }
    public LocationId LocationId { get; private set;}
    public LocationId FromLocationId { get; private set; }
    public LocationId ToLocationId { get; private set; }

    public IReadOnlyList<LocationId> Requires => [FromLocationId, ToLocationId];
    
    public BetweenInstruction(
        uint lineNumber,
        LocationId locationId,
        LocationId fromLocationId,
        LocationId ttoLocationId)
    {
        LineNumber = lineNumber;
        LocationId = locationId;
        FromLocationId = fromLocationId;
        ToLocationId = ttoLocationId;
    }

    public bool References(LocationId locationLocationId)
    {
        return FromLocationId == locationLocationId || ToLocationId == locationLocationId;
    }

    public bool References(IInstruction instruction)
    {
        if (instruction is OffsetFromInstruction offsetFromCoordinates)
        {
            return FromLocationId == offsetFromCoordinates.FromLocationId || ToLocationId == offsetFromCoordinates.FromLocationId;
        }
        
        if (instruction is BetweenInstruction betweenCoordinates)
        {
            return FromLocationId == betweenCoordinates.FromLocationId
                || ToLocationId == betweenCoordinates.FromLocationId
                || FromLocationId == betweenCoordinates.ToLocationId
                || ToLocationId == betweenCoordinates.ToLocationId;
        }
        
        return false;
    }
    
    public IInstruction? Resolve(Instructions instructions)
    {
        //Console.WriteLine($"[{string.Join(" > ", queriedLocations.Reverse())}] Resolving coordinates between location {FromId} and {ToId}");

        if (!instructions.ByLocationId.TryGetValue(FromLocationId, out Location? fromLocation))
        {
            Console.WriteLine($"Could not find location {FromLocationId}");
            return null;
        }
    
        if (!fromLocation.IsKnown)
        {
            fromLocation.Resolve([], [], instructions);
        }
        
        if (!instructions.ByLocationId.TryGetValue(ToLocationId, out Location? toLocation))
        {
            Console.WriteLine($"Could not find location {ToLocationId}");
            return null;
        }
    
        if (!toLocation.IsKnown)
        {
            toLocation.Resolve([], [], instructions);
        }
        
        if (!instructions.ByLocationId.TryGetValue(LocationId, out Location? location))
        {
            Console.WriteLine($"Could not find location {LocationId}");
            return null;
        }
        
        //KnownInstruction here = location.KnownInstruction;

        if (!fromLocation.IsKnown || !toLocation.IsKnown)
        {
            Console.WriteLine($"Could not resolve coordinates between location {FromLocationId} and {ToLocationId}");
            return null;
        }

        KnownInstruction from = fromLocation.KnownInstruction;
        KnownInstruction to = toLocation.KnownInstruction;

        var knownCoordinates = new KnownInstruction(
            LineNumber,
            LocationId,
            from.X + (int)((to.X - from.X) / 2d),
            from.Y + (int)((to.Y - from.Y) / 2d));
        
        Console.WriteLine($"[{LocationId}] Resolved coordinates between location {FromLocationId} and {ToLocationId} to {knownCoordinates}");
        
        return knownCoordinates;
    }

    public (bool, DuplicatedInstructions?) IsDuplicate(IInstruction otherInstruction)
    {
        if (otherInstruction is not BetweenInstruction other)
        {
            return (false, null);
        }

        if ((FromLocationId == other.FromLocationId && ToLocationId == other.ToLocationId) ||
            (FromLocationId == other.ToLocationId && ToLocationId == other.FromLocationId))
        {
            return (true, new DuplicatedInstructions(LocationId, LineNumber, other.LocationId, other.LineNumber));
        }

        if (LocationId != other.LocationId)
        {
            return (false, null);
        }

        // Equal midpoints with one common endpoint imply equal opposite endpoints.
        if (FromLocationId == other.FromLocationId || FromLocationId == other.ToLocationId)
        {
            var opposite = FromLocationId == other.FromLocationId ? other.ToLocationId : other.FromLocationId;
            return (true, new DuplicatedInstructions(ToLocationId, LineNumber, opposite, other.LineNumber));
        }

        if (ToLocationId == other.FromLocationId || ToLocationId == other.ToLocationId)
        {
            var opposite = ToLocationId == other.FromLocationId ? other.ToLocationId : other.FromLocationId;
            return (true, new DuplicatedInstructions(FromLocationId, LineNumber, opposite, other.LineNumber));
        }

        return (false, null);
    }

    public override string ToString()
    {
        return $"Between {FromLocationId} and {ToLocationId}";
    }

    public void Substitute(IReadOnlyCollection<SubstitutedLocationId> substitutedLocationIds)
    {
        LocationId = substitutedLocationIds.GetReplacementOrDefault(LocationId);
        FromLocationId = substitutedLocationIds.GetReplacementOrDefault(FromLocationId);
        ToLocationId = substitutedLocationIds.GetReplacementOrDefault(ToLocationId);
    }
}