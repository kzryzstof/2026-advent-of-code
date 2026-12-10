using Octelys.AdventOfCode.ObscuredAirfield.Entities;

namespace Octelys.AdventOfCode.ObscuredAirfield.Services;

public static class ObjectCoordinatesMapper
{
    public static void Map(ICollection<Light> lights)
    {
        ICollection<Light> copyLights = new List<Light>(lights);
            
        //  Find the first corner which has only connections to the same depth.
        Light firstCorner = copyLights
            .Where(light => light.Depth == 1)
            .First(light => light.IsCorner);

        uint currentDepth = 1;
        int x = 0, y = 0;

        var signofNextOffsetX = 1; 
        var signofNextOffsetY = -1;
        bool changedDepth = false;
        
        int offsetX = 0, offsetY = 1;
        
        Light currentLight = firstCorner;
        
        do
        {
            changedDepth = false;
            
            currentLight.ObjectCoordinates = new Coordinates(x, y);

            if (!currentLight.TryGetNextLightToMap(currentLight.Depth, out Light? nextLight))
            {
                currentDepth++;

                if (!currentLight.TryGetNextLightToMap(currentDepth, out nextLight))
                {
                    //  No more lights to map.
                    break;
                }

                y++;
                changedDepth = true;
            }
            else
            {
                x += offsetX;
                y += offsetY;
            }

            if (nextLight!.IsCorner || changedDepth)
            {
                //  Alternate the offset direction when we reach a corner.
                offsetX = Alternate(offsetX, ref signofNextOffsetX);
                offsetY = Alternate(offsetY, ref signofNextOffsetY);
            }
            
            currentLight = nextLight;
            
        } while(true);
    }

    private static int Alternate(
        int offset,
        ref int signofNextOffset)
    {
        if (Math.Abs(offset)== 1)
        {
            offset = 0;
        }
        else
        {
            offset = signofNextOffset;
            signofNextOffset *= -1;
        }

        return offset;
    }
}