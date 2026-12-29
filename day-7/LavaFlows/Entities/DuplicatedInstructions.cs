using System.Diagnostics;

namespace Octelys.AdventOfCode.LavaFlows.Entities;

[DebuggerDisplay("Original: {Original}, Duplicate: {Duplicate}")]
public readonly record struct DuplicatedInstructions
(
    LocationId Original,
    uint OriginalLineNumber,
    LocationId Duplicate,
    uint DuplicateLineNumber
);