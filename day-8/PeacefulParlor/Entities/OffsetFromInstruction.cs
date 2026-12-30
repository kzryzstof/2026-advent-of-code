using System.Diagnostics;
using Octelys.AdventOfCode.PeacefulParlor.Extensions;

namespace Octelys.AdventOfCode.PeacefulParlor.Entities;

[DebuggerDisplay("[{LineNumber}] Offset from {FromLocationId} by {Offset}")]
public sealed class OffsetFromInstruction : IInstruction
{
    public uint LineNumber { get; }
    public LocationId LocationId { get; private set; }
    public LocationId FromLocationId { get; private set; }
    public Offset Offset { get; }

    public IReadOnlyList<LocationId> Requires => [FromLocationId];
    
    public OffsetFromInstruction(
        uint lineNumber,
        LocationId locationId,
        LocationId fromLocationId,
        Offset offset)
    {
        LineNumber = lineNumber;
        LocationId = locationId;
        FromLocationId = fromLocationId;
        Offset = offset;
    }

    public bool References(LocationId locationLocationId)
    {
        return FromLocationId == locationLocationId;
    }
    
    public bool References(IInstruction instruction)
    {
        if (instruction is OffsetFromInstruction offsetFromCoordinates)
        {
            return FromLocationId == offsetFromCoordinates.FromLocationId;
        }
        
        if (instruction is BetweenInstruction betweenCoordinates)
        {
            return FromLocationId == betweenCoordinates.FromLocationId || FromLocationId == betweenCoordinates.ToLocationId;
        }
        
        return false;
    }
    
    public IInstruction? Resolve(Instructions instructions)
    {
        //Console.WriteLine($"[{string.Join(" > ", queriedLocations.Reverse())}] Resolving coordinates offset from location {FromId} by {Offset}");
    
        if (!instructions.ByLocationId.TryGetValue(FromLocationId, out Location? fromLocation))
        {
            return null;
        }

        if (!fromLocation.IsKnown)
        {
            fromLocation.Resolve([], [], instructions);

            if (!fromLocation.IsKnown)
            {
                return null;
            }
        }
        
        KnownInstruction fromCoordinates = fromLocation.KnownInstruction;
        
        var knownCoordinates = new KnownInstruction(
            LineNumber,
            LocationId,
            fromCoordinates.X + Offset.X,
            fromCoordinates.Y + Offset.Y);
        
        Console.WriteLine($"[{LocationId}] Resolved coordinates offset from location {FromLocationId} by {Offset} to [{knownCoordinates.X},{knownCoordinates.Y}]");
    
        return knownCoordinates;
    }

    public (bool, DuplicatedInstructions?) IsDuplicate(IInstruction otherInstruction)
    {
        if (otherInstruction is not OffsetFromInstruction other)
        {
            return (false, null);
        }

        if (!Offset.Equals(other.Offset))
        {
            return (false, null);
        }

        if (FromLocationId == other.FromLocationId && LocationId != other.LocationId)
        {
            return (true, new DuplicatedInstructions(
                LocationId,
                LineNumber,
                other.LocationId,
                other.LineNumber));
        }

        if (FromLocationId != other.FromLocationId && LocationId == other.LocationId)
        {
            return (true, new DuplicatedInstructions(
                FromLocationId,
                LineNumber,
                other.FromLocationId,
                other.LineNumber));
        }

        return (false, null);
    }

    public void Substitute(IReadOnlyCollection<SubstitutedLocationId> substitutedLocationIds)
    {
        LocationId = substitutedLocationIds.GetReplacementOrDefault(LocationId);
        FromLocationId = substitutedLocationIds.GetReplacementOrDefault(FromLocationId);
    }
    
    public override string ToString()
    {
        return $"Offset from {FromLocationId} by {Offset}";
    }
}