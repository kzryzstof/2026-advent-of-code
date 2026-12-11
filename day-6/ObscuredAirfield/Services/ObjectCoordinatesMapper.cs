using Octelys.AdventOfCode.ObscuredAirfield.Entities;

namespace Octelys.AdventOfCode.ObscuredAirfield.Services;

public static class ObjectCoordinatesMapper
{
    //  Assigns "Object Coordinates" to the lights based on their depth and connections.
    //  The lights are mapped in a spiral pattern, starting from the outer lights (depth 1)
    //  and moving inward to the center light (highest depth).
    public static void Map(ICollection<Light> lights)
    {
        ICollection<Light> copyLights = new List<Light>(lights);
            
        //  Find the first corner which has only connections to the same depth.
        Light firstCorner = copyLights
            .Where(light => light.Depth == 1)
            .First(light => light.Connections.Count == 2);

        uint currentDepth = 1;
        int x = 0, y = 0;

        var signofNextOffsetX = 1; 
        var signofNextOffsetY = -1;
        
        int offsetX = 0, offsetY = 1;
        
        Light currentLight = firstCorner;
        
        do
        {
            currentLight.ObjectCoordinates = new Coordinates(x, y);

            if (!currentLight.TryGetNextLightToMap(currentLight.Depth, out Light? nextLight))
            {
                //  Go to the next depth layer and start mapping from the first light of that depth.
                currentDepth++;
                y += offsetY;

                if (!currentLight.TryGetNextLightToMap(currentDepth, out nextLight))
                {
                    //  No more lights to map.
                    break;
                }
            }
            else
            {
                x += offsetX;
                y += offsetY;
            }

            if (x < 0 || y < 0)
            {
                //  Yeah, I've had some issues with the coordinates mapping,
                //  so I added this check to make sure we don't go out of bounds.
                throw new InvalidOperationException($"Invalid coordinates [{x},{y}] for light '{currentLight.Id}'");
            }

            //  Checks if we reached a corner and need to alternate the offset direction.
            //  Offsets goes from:
            //  (0,1) -> (1,0) -> (0,-1) -> (-1,0) -> (0,1) -> ...
            if (MustAlternateOffsets(nextLight!))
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
        if (Math.Abs(offset) == 1)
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

    private static bool MustAlternateOffsets(Light light)
    {
        return 
            //  On the first layer, corners only have two connections
            light is { Depth: 1, Connections.Count: 2 }
            //  And the rest of the layers can only have one unassigned connection
            || (light.Depth >= 1 && light.Connections.Count(l => l.ObjectCoordinates is null) <= 1);
    }
}