using Octelys.AdventOfCode.LavaFlows.Entities;

namespace Octelys.AdventOfCode.LavaFlows.Extensions;

public sealed record SubstitutedLocationId
(
    LocationId Removed,
    LocationId Kept
);