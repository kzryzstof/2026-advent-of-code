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

var usedLocations = instructions
    .Locations
    .Where(l => !unusedLocations.Contains(l.Key))
    .ToDictionary(l => l.Key, l => l.Value);

var knownLocations = usedLocations.Values.Where(l => l.Coordinates.Any(c => c is KnownCoordinates)).ToList();

Console.WriteLine($"[{instructions.Locations.Count}] instructions read ({unusedLocations.Count} locations are unused, {knownLocations.Count} are known).");