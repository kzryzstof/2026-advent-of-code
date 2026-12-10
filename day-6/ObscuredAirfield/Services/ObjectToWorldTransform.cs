using Octelys.AdventOfCode.ObscuredAirfield.Entities;

namespace Octelys.AdventOfCode.ObscuredAirfield.Services;

public readonly record struct ObjectToWorldTransform(
    long DeltaX,
    long DeltaY)
{
    public static ObjectToWorldTransform Transform(
        ICollection<Light> allLights,
        Light[] knownLights)
    {
        var sideLength = 1 + (allLights.Count(light => light.Depth == 1) / 4);
        
        for (int rotation = 0; rotation < 4; rotation++)
        {
            long deltaX1 = knownLights[0].WorldCoordinates!.Value.X - knownLights[0].ObjectCoordinates!.Value.X;
            long deltaY1 = knownLights[0].WorldCoordinates!.Value.Y - knownLights[0].ObjectCoordinates!.Value.Y;

            long deltaX2 = knownLights[1].WorldCoordinates!.Value.X - knownLights[1].ObjectCoordinates!.Value.X;
            long deltaY2 = knownLights[1].WorldCoordinates!.Value.Y - knownLights[1].ObjectCoordinates!.Value.Y;

            long deltaX3 = knownLights[2].WorldCoordinates!.Value.X - knownLights[2].ObjectCoordinates!.Value.X;
            long deltaY3 = knownLights[2].WorldCoordinates!.Value.Y - knownLights[2].ObjectCoordinates!.Value.Y;

            if (deltaX1 == deltaX2 && deltaX2 == deltaX3 && deltaY1 == deltaY2 && deltaY2 == deltaY3)
            {
                return new ObjectToWorldTransform(deltaX3, deltaY3);
            }
            
            foreach (var light in allLights)
            {
                //  (y, n - 1 - x);
                light.ObjectCoordinates = new Coordinates(
                    light.ObjectCoordinates!.Value.Y,
                    sideLength - 1 - light.ObjectCoordinates!.Value.X);
            }
        }

        throw new Exception("Unable to find transposition");
    }

    public void SetWorldCoordinates(Light light)
    {
        light.WorldCoordinates = new Coordinates(
            light.ObjectCoordinates!.Value.Y + DeltaX,
            light.ObjectCoordinates!.Value.X + DeltaY);
    }
}