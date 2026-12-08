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

Light centeredLight = CenterFinder.FindCenter(lights.Values);

//  1630 too high
//  790 too high.
Console.WriteLine($"Centered light: {centeredLight.Id}");