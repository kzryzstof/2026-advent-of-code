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

var light1 = lights.Single(l => l.Value.Id == "1");
light1.Value.WorldCoordinates = new Coordinates(47, 30);
        
var light2 = lights.Single(l => l.Value.Id == "2");
light2.Value.WorldCoordinates = new Coordinates(29, 59);
        
var light3 = lights.Single(l => l.Value.Id == "3");
light3.Value.WorldCoordinates = new Coordinates(56, 35);

//  1630 too high
//  790 too high.
Console.WriteLine($"Centered light: {light1.Value.Id}");