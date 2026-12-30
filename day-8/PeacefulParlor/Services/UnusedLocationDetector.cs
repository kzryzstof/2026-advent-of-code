using Octelys.AdventOfCode.PeacefulParlor.Entities;

namespace Octelys.AdventOfCode.PeacefulParlor.Services;

public static class UnusedLocationDetector
{
   public static HashSet<LocationId> DetectUnusedLocations(Instructions instructions, LocationId keptLocation)
   {
       var unusedLocationIds = new HashSet<LocationId>();

       // foreach (Location location in instructions.ByLocationId.Values.Where(l => l.LocationId != keptLocation))
       // {
       //     bool isUsed = instructions
       //             .ByLocationId
       //             .Where(l => l.Key != location.LocationId)
       //             .Any(l => l.Value.References(location.LocationId));
       //
       //     if (!isUsed)
       //     {
       //         unusedLocationIds.Add(location.LocationId);
       //     }
       // }

       return unusedLocationIds;
   }
}