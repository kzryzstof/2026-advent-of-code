using Octelys.AdventOfCode.LavaFlows.Entities;

namespace Octelys.AdventOfCode.LavaFlows.Services;

public readonly record struct ObjectToWorldTransform(
    long DeltaX,
    long DeltaY)
{
    public static ObjectToWorldTransform Transform(
        ICollection<Light> allLights,
        Light[] knownLights)
    {
        if (TryRotations(allLights, knownLights, out ObjectToWorldTransform? objectToWorldTransform))
        {
            return objectToWorldTransform!.Value;
        }
        
        Transpose(allLights);

        if (TryRotations(allLights, knownLights, out objectToWorldTransform))
        {
            return objectToWorldTransform!.Value;
        }

        throw new Exception("Unable to find transposition");
    }

    private static bool TryRotations(
        ICollection<Light> allLights,
        Light[] knownLights,
        out ObjectToWorldTransform? objectToWorldTransform)
    {
        objectToWorldTransform = null;
        
        for (var rotation = 0; rotation < 4; rotation++)
        {
            if (TryAlign(knownLights, out ObjectToWorldTransform? otherObjectToWorldTransform))
            {
                objectToWorldTransform = otherObjectToWorldTransform!.Value;
                return true;
            }

            Rotate(allLights);
        }

        /*
        Transpose(allLights);

        for (var rotation = 0; rotation < 4; rotation++)
        {
            if (TryAlign(knownLights, out ObjectToWorldTransform? otherObjectToWorldTransform))
            {
                objectToWorldTransform = otherObjectToWorldTransform!.Value;
                return true;
            }

            Rotate(allLights, sideLength);
        }

        Transpose(allLights);
        
        VerticalFlip(allLights);
        
        if (TryAlign(knownLights, out ObjectToWorldTransform? otherObjectToWorldTransform))
        {
            objectToWorldTransform = otherObjectToWorldTransform!.Value;
            return true;
        }
        
        HorizontalFlip(allLights);

        if (TryAlign(knownLights, out otherObjectToWorldTransform))
        {
            objectToWorldTransform = otherObjectToWorldTransform!.Value;
            return true;
        }
        
        for (var rotation = 0; rotation < 4; rotation++)
        {
            if (TryAlign(knownLights, out otherObjectToWorldTransform))
            {
                objectToWorldTransform = otherObjectToWorldTransform!.Value;
                return true;
            }

            Rotate(allLights);
        }*/

        return false;
    }

    private static bool TryAlign(Light[] knownLights, out ObjectToWorldTransform? objectToWorldTransform)
    {
        objectToWorldTransform = null;
        
        var deltaX1 = knownLights[0].WorldCoordinates!.Value.X - knownLights[0].ObjectCoordinates!.Value.X;
        var deltaY1 = knownLights[0].WorldCoordinates!.Value.Y - knownLights[0].ObjectCoordinates!.Value.Y;

        var deltaX2 = knownLights[1].WorldCoordinates!.Value.X - knownLights[1].ObjectCoordinates!.Value.X;
        var deltaY2 = knownLights[1].WorldCoordinates!.Value.Y - knownLights[1].ObjectCoordinates!.Value.Y;

        var deltaX3 = knownLights[2].WorldCoordinates!.Value.X - knownLights[2].ObjectCoordinates!.Value.X;
        var deltaY3 = knownLights[2].WorldCoordinates!.Value.Y - knownLights[2].ObjectCoordinates!.Value.Y;

        if (deltaX1 != deltaX2 || deltaX2 != deltaX3 || deltaY1 != deltaY2 || deltaY2 != deltaY3)
        {
            return false;
        }
        
        objectToWorldTransform = new ObjectToWorldTransform(deltaX3, deltaY3);
        return true;
    }
    
    private static void HorizontalFlip(ICollection<Light> allLights)
    {
        foreach (Light light in allLights)
        {
            var sideLength = 1 + allLights.Count(l => l.Depth == light.Depth) / 4;

            light.ObjectCoordinates = new KnownCoordinates(
                sideLength - 1 - light.ObjectCoordinates!.Value.X,
                light.ObjectCoordinates!.Value.Y);
        }
    }
    
    private static void VerticalFlip(ICollection<Light> allLights)
    {
        foreach (Light light in allLights)
        {
            var sideLength = 1 + allLights.Count(l => l.Depth == light.Depth) / 4;

            light.ObjectCoordinates = new KnownCoordinates(
                light.ObjectCoordinates!.Value.X,
                sideLength - 1 - light.ObjectCoordinates!.Value.Y);
        }
    }

    public static void Rotate(ICollection<Light> allLights)
    {
        int sideLength = 1 + allLights.Count(l => l.Depth == 1) / 4;

        foreach (Light light in allLights)
        {
            //  (y, n - 1 - x);
            light.ObjectCoordinates = new KnownCoordinates(
                light.ObjectCoordinates!.Value.Y,
                sideLength - 1 - light.ObjectCoordinates!.Value.X);
        }
    }

    private static void Transpose(ICollection<Light> allLights)
    {
        foreach (Light light in allLights)
        {
            light.ObjectCoordinates = new KnownCoordinates(
                light.ObjectCoordinates!.Value.Y,
                light.ObjectCoordinates!.Value.X);
        }
    }

    public void SetWorldCoordinates(Light light)
    {
        light.WorldCoordinates = new KnownCoordinates(
            light.ObjectCoordinates!.Value.X + DeltaX,
            light.ObjectCoordinates!.Value.Y + DeltaY);
    }
}