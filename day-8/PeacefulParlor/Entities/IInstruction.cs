using Octelys.AdventOfCode.PeacefulParlor.Extensions;

namespace Octelys.AdventOfCode.PeacefulParlor.Entities;

public interface IInstruction
{
    uint LineNumber { get; }
    
    LocationId LocationId { get; }
    
    IReadOnlyList<LocationId> Requires { get; }
    
    bool References(LocationId locationLocationId);
    
    bool References(IInstruction instruction);
    
    void Substitute(IReadOnlyCollection<SubstitutedLocationId> substitutedLocationIds);

    IInstruction? Resolve(Instructions instructions);

    (bool, DuplicatedInstructions?) IsDuplicate(IInstruction otherInstruction);
}