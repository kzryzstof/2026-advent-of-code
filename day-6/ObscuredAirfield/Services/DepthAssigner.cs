using Octelys.AdventOfCode.ObscuredAirfield.Entities;

namespace Octelys.AdventOfCode.ObscuredAirfield.Services;

public static class DepthAssigner
{
    public static void Assign(ICollection<Light> lights)
    {
        uint outerDepth = 1;
        
        var borderLights = lights
            .Where(light => light.IsBorder)
            .ToList();

        foreach (Light borderLight in borderLights)
        {
            borderLight.Depth = outerDepth;
        }

        var previousDepth = outerDepth;
        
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