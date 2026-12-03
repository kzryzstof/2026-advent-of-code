using System.Text;

namespace Octelys.AdventOfCode.FulminatingFarmland.Services;

public class ProgramRunner
{
    public static string Optimize(string instructions)
    {
        StringBuilder optimizedInstructions = new();

        foreach (var nextOptimumWaypoint in Constants.OptimizedWaypointsPattern)
        {
            var optimumWaypointCount = instructions.Count(c => c == nextOptimumWaypoint);
            optimizedInstructions.Append(nextOptimumWaypoint, optimumWaypointCount);
        }
        
        
        return optimizedInstructions.ToString();
    }
    
    public static long Run(string instructions)
    {
        long totalDistance = 0;
        var currentWaypoint = Constants.Pattern[0];

        foreach (var nextWaypoint in instructions)
        {
            //  Finds out where we are vs where we need to go within the pattern.
            var currentWaypointIndex = Constants.Pattern.IndexOf(currentWaypoint);
            var nextWaypointIndex = Constants.Pattern.IndexOf(nextWaypoint);

            if (currentWaypointIndex < nextWaypointIndex)
            {
                //  Travel to the next waypoint in the pattern.
                totalDistance += nextWaypointIndex - currentWaypointIndex;

                currentWaypoint = nextWaypoint;
            }
            else if (currentWaypointIndex == nextWaypointIndex)
            {
                //  We travel all the waypoints pattern.
                totalDistance += Constants.Pattern.Length;
                
                //  The waypoint remains the same.
            }
            else if (currentWaypointIndex > nextWaypointIndex)
            {
                //  Wrap around the end of the pattern to reach the next waypoint.
                totalDistance += Constants.Pattern.Length - (currentWaypointIndex - nextWaypointIndex);
                
                currentWaypoint = nextWaypoint;
            }
        }
        
        return totalDistance;
    }
}