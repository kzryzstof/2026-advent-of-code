using Octelys.AdventOfCode.ObscuredAirfield.Entities;

namespace Octelys.AdventOfCode.ObscuredAirfield.Services;

public static class DepthAssigner
{
    //  Assign depths to the lights based on their distance from the border.
    //  This helped me navigate the lights in a more structured way.
    //  The light at the center is the one that has the highest depth,
    //  and the lights at the border have a depth of 1.
    //  
    //  The algorithm starts from the outer lights (the ones that have less than 4 connections)
    //  and assigns them a depth of 1. Then it iteratively assigns depths to the lights that are
    //  connected to the previous depth, until all lights have a depth assigned.
    public static void Assign(ICollection<Light> lights)
    {
        const uint OuterDepth = 1;
        
        var borderLights = lights
            .Where(light => light.IsBorder)
            .ToList();

        foreach (Light borderLight in borderLights)
        {
            borderLight.Depth = OuterDepth;
        }

        var previousDepth = OuterDepth;
        
        do
        {
            var nextDepth = previousDepth + 1;

            var nextDepthLights = lights
                .Where(light => light.Depth == Constants.UnassignedDepth)
                .Where(light => light.IsConnectedTo(previousDepth))
                .ToList();

            if (!nextDepthLights.Any())
            {
                return;
            }
            
            foreach(Light nextDepthLight in nextDepthLights)
            {
                nextDepthLight.Depth = nextDepth;
            }
            
            previousDepth = nextDepth;

        } while (true);
    }
}