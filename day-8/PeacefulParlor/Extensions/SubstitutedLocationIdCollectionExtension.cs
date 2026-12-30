using Octelys.AdventOfCode.PeacefulParlor.Entities;

namespace Octelys.AdventOfCode.PeacefulParlor.Extensions;

public static class SubstitutedLocationIdCollectionExtension
{
    public static LocationId GetReplacementOrDefault(
        this IReadOnlyCollection<SubstitutedLocationId> substitutedLocationIds,
        LocationId locationId)
    {
        SubstitutedLocationId? replacedLocationId = substitutedLocationIds.FirstOrDefault(s => s.Removed == locationId);

        if (replacedLocationId is null)
        {
            return locationId;
        }
        
        return replacedLocationId.Kept ;
    }
}