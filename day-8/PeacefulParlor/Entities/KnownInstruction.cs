using System.Diagnostics;
using Octelys.AdventOfCode.PeacefulParlor.Extensions;

namespace Octelys.AdventOfCode.PeacefulParlor.Entities;

[DebuggerDisplay("[{LineNumber}] Known {X},{Y}")]
public sealed class KnownInstruction : IInstruction
{
    public uint LineNumber { get; }
    public LocationId LocationId { get; private set; }
    public long X { get; }
    public long Y { get; }

    public IReadOnlyList<LocationId> Requires => [];

    public KnownInstruction(
        uint lineNumber,
        LocationId locationId,
        long x,
        long y)
    {
        LineNumber = lineNumber;
        LocationId = locationId;
        X = x;
        Y = y;
    }

    public bool References(LocationId locationLocationId)
    {
        return false;
    }

    public bool References(IInstruction instruction)
    {
        return instruction is KnownInstruction kc && kc.X == X && kc.Y == Y;
    }
    
    public IInstruction Resolve(Instructions instructions)
    {
        Console.WriteLine($"Resolving known coordinates [{X},{Y}]");
    
        return new KnownInstruction(LineNumber, LocationId, X, Y);
    }

    public void Substitute(IReadOnlyCollection<SubstitutedLocationId> substitutedLocationIds)
    {
        LocationId = substitutedLocationIds.GetReplacementOrDefault(LocationId);
    }

    public (bool, DuplicatedInstructions?) IsDuplicate(IInstruction otherInstruction)
    {
        if (otherInstruction is not KnownInstruction other)
        {
            return (false, null);
        }

        if (LocationId == other.LocationId && X == other.X && Y == other.Y)
        {
            return (true, new DuplicatedInstructions(
                LocationId,
                LineNumber,
                other.LocationId,
                other.LineNumber));
        }

        return (false, null);
    }
    
    public override string ToString()
    {
        return $"[{X},{Y}]";
    }
}
