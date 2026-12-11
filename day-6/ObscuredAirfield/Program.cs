using System.Diagnostics;
using System.Reflection;
using Octelys.AdventOfCode.ObscuredAirfield.Entities;
using Octelys.AdventOfCode.ObscuredAirfield.IO;
using Octelys.AdventOfCode.ObscuredAirfield.Services;

Stream? inputStream = Assembly
    .GetExecutingAssembly()
    .GetManifestResourceStream("Octelys.AdventOfCode.ObscuredAirfield.Resources.input.txt");

if (inputStream is null)
{
    Console.WriteLine("Input stream is null");
    return;
}

var lights = await LightsReader.ReadAsync(inputStream);

DepthAssigner.Assign(lights.Values);

ObjectCoordinatesMapper.Map(lights.Values);

var light1 = lights.Single(l => l.Value.Id == "1");
light1.Value.WorldCoordinates = new Coordinates(47, 30);
        
var light2 = lights.Single(l => l.Value.Id == "2");
light2.Value.WorldCoordinates = new Coordinates(29, 59);
        
var light3 = lights.Single(l => l.Value.Id == "3");
light3.Value.WorldCoordinates = new Coordinates(56, 35);

ObjectToWorldTransform affineTransform = ObjectToWorldTransform.Transform(lights.Values, [light1.Value, light2.Value, light3.Value]);
        
foreach(Light light in lights.Values)
{
    affineTransform.SetWorldCoordinates(light);

    var duplicatedLights = lights
        .Values
        .Where(l => l.WorldCoordinates.HasValue)
        .Where(l => l.WorldCoordinates!.Value.X == light.WorldCoordinates!.Value.X &&
                    l.WorldCoordinates!.Value.Y == light.WorldCoordinates!.Value.Y)
        .ToList();
    
    if (duplicatedLights.Count > 1)
    {
        Console.WriteLine($"Light {light.Id} is located at [{light.WorldCoordinates!.Value.X},{light.WorldCoordinates!.Value.Y}]");
    }
}

Light otherLight = lights.Single(l => l.Value.Id == "53").Value;
affineTransform.SetWorldCoordinates(otherLight);

Light otherOtherLight = lights.Single(l => l.Value.Id == "1012").Value;
affineTransform.SetWorldCoordinates(otherOtherLight);

Light light2026 = lights.Single(l => l.Value.Id == "2026").Value;
affineTransform.SetWorldCoordinates(light2026);

Console.WriteLine($"Light 2026 is located at [{light2026.WorldCoordinates!.Value.X},{light2026.WorldCoordinates!.Value.Y}]");