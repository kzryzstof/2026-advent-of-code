using System.Diagnostics;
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

Console.WriteLine($"[{instructions.Locations.Count}] instructions read ({unusedLocations.Count} are unused).");