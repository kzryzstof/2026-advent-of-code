using System.Diagnostics;

namespace Octelys.AdventOfCode.PeacefulParlor.Entities;

[DebuggerDisplay("Original: {Original}, Duplicate: {Duplicate}")]
public readonly record struct DuplicatedInstructions
(
    LocationId Original,
    uint OriginalLineNumber,
    LocationId Duplicate,
    uint DuplicateLineNumber
);