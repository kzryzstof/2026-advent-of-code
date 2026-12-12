using System.Runtime.CompilerServices;
using Octelys.AdventOfCode.LavaFlows.Entities;

namespace Octelys.AdventOfCode.LavaFlows.Services;

public static class UnusedLocationDetector
{
   public static HashSet<string> DetectUnusedLocations(Instructions instructions)
   {
       var unusedLocationIds = new HashSet<string>();

       foreach (Location location in instructions.Locations.Values.Where(l => !string.Equals(l.Id, Constants.ShovelLocation, StringComparison.OrdinalIgnoreCase)))
       {
           if (location.Coordinates is { } and not KnownCoordinates)
           {
               if (instructions
                   .Locations
                   .Where(l => !string.Equals(l.Key, location.Id, StringComparison.OrdinalIgnoreCase))
                   .Any(l => l.Value.References(location.Id)))
               {
                   continue;
               }
               
               unusedLocationIds.Add(location.Id);
           }
       }

       return unusedLocationIds;
   }
}