using Octelys.AdventOfCode.PeacefulParlor.Entities;

namespace Octelys.AdventOfCode.PeacefulParlor.Extensions;

public sealed record SubstitutedLocationId
(
    LocationId Removed,
    LocationId Kept
);