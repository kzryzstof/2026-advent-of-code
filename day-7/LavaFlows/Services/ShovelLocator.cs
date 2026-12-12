using Octelys.AdventOfCode.LavaFlows.Entities;

namespace Octelys.AdventOfCode.LavaFlows.Services;

public static class ShovelLocator
{
    public static KnownCoordinates? Locate(Instructions instructions)
    {
        Location shovelLocation = instructions.Locations[Constants.ShovelLocation];

        return shovelLocation.Resolve(instructions);
    }
}