using Octelys.AdventOfCode.ObscuredAirfield.Entities;

namespace Octelys.AdventOfCode.ObscuredAirfield.Services;

public static class CenterFinder
{
    public static Light FindCenter
    (
        ICollection<Light> lights
    )
    {
        DepthAssigner.Assign(lights);
        
        return lights.First(light => light.Depth == lights.Max(l => l.Depth));
    }
}