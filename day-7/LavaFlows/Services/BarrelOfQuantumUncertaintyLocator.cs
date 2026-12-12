using Octelys.AdventOfCode.LavaFlows.Entities;

namespace Octelys.AdventOfCode.LavaFlows.Services;

public static class BarrelOfQuantumUncertaintyLocator
{
    public static KnownCoordinates? Locate(Instructions instructions)
    {
        Location barrelLocation = instructions.Locations[Constants.BarrelOfQuantumUncertainty];

        return barrelLocation.Resolve(instructions);
    }
}