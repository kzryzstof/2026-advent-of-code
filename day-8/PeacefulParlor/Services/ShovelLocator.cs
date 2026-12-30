using Octelys.AdventOfCode.PeacefulParlor.Entities;

namespace Octelys.AdventOfCode.PeacefulParlor.Services;

public static class ShovelLocator
{
    private static readonly Stack<LocationId> QueriedLocations = new ();
    private static readonly HashSet<LocationId> DeadEnds = new ();

    public static KnownInstruction? Locate(Instructions instructions)
    {
        //Location shovelLocation = instructions.ByLocationId[Constants.ShovelLocation];

        //return shovelLocation.Resolve(QueriedLocations, DeadEnds, instructions);

        return null;
    }
}