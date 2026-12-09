using Octelys.AdventOfCode.ObscuredAirfield.Entities;

namespace Octelys.AdventOfCode.ObscuredAirfield.Services;

public static class ObjectCoordinatesMapper
{
    public static void Map(ICollection<Light> lights)
    {
        ICollection<Light> copyLights = new List<Light>(lights);
            
        //  Find the first corner which has only connections to the same depth.
        var firstCorner = copyLights
            .Where(light => light.Depth == 1)
            .First(light => light.IsCorner);

        uint currentDepth = 1;
        int x = 0, y = 0;

        int signofNextOffsetX = 1; 
        int signofNextOffsetY = -1;
        
        int offsetX = 0, offsetY = 1;
        
        Light currentLight = firstCorner;
        
        do
        {
            currentLight.ObjectCoordinates = new Coordinates(x, y);

            if (!currentLight.TryGetNextLightToMap(currentLight.Depth, out Light? nextLight))
            {
                currentDepth++;
                
                if(!currentLight.TryGetNextLightToMap(currentDepth, out nextLight))
                {
                    //  No more lights to map.
                    break;
                }

                currentLight = nextLight!;
                continue;
            }

            x += offsetX;
            y += offsetY;
            
            if (nextLight!.IsCorner)
            {
                if (offsetX == 1)
                {
                    offsetX = 0;
                }
                else
                {
                    offsetX = signofNextOffsetX;
                    signofNextOffsetX *= -1;
                }

                if (offsetY == 1)
                {
                    offsetY = 0;
                }
                else
                {
                    offsetY = signofNextOffsetY;
                    signofNextOffsetY *= -1;
                }
            }
            
            currentLight = nextLight;
            
        } while(true);
    }
}