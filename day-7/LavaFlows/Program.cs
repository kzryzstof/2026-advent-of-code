using System.Reflection;
using Octelys.AdventOfCode.LavaFlows.Entities;
using Octelys.AdventOfCode.LavaFlows.IO;
using Octelys.AdventOfCode.LavaFlows.Services;

Stream? inputStream = Assembly
    .GetExecutingAssembly()
    .GetManifestResourceStream("Octelys.AdventOfCode.LavaFlows.Resources.input.txt");

if (inputStream is null)
{
    Console.WriteLine("Input stream is null");
    return;
}

Instructions instructions = await InstructionsReader.ReadAsync(inputStream);

var unusedLocations = UnusedLocationDetector.DetectUnusedLocations(instructions);

var usedLocations = new Instructions(
    instructions
        .Locations
        .Where(l => !unusedLocations.Contains(l.Key))
        .Select(l => l.Value)
        .ToList());

Console.WriteLine($"[{instructions.Locations.Count}] instructions read ({unusedLocations.Count} locations are unused)");

KnownCoordinates shovelLocation = ShovelLocator.Locate(usedLocations);

Console.WriteLine($"Shovel is located at [{shovelLocation.X},{shovelLocation.Y}]");