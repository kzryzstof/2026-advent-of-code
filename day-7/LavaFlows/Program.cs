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

Instructions originalInstructions = await InstructionsReader.ReadAsync(inputStream);

var shovelUnusedLocations = UnusedLocationDetector.DetectUnusedLocations(originalInstructions, Constants.ShovelLocation);

var shovelInstructions = new Instructions(
    originalInstructions
        .Locations
        .Where(l => !shovelUnusedLocations.Contains(l.Key))
        .Select(l => l.Value)
        .ToList());

Console.WriteLine($"[{originalInstructions.Locations.Count}] instructions read ({shovelUnusedLocations.Count} locations are unused)");

KnownCoordinates? shovelLocation = ShovelLocator.Locate(shovelInstructions);

Console.WriteLine($"Shovel is located at [{shovelLocation!.Value.X},{shovelLocation!.Value.Y}]");

Console.WriteLine("--------------------------------");

var barrelUnusedLocations = UnusedLocationDetector.DetectUnusedLocations(originalInstructions, Constants.BarrelOfQuantumUncertainty);

var barrelInstructions = new Instructions(
    originalInstructions
        .Locations
        .Where(l => !barrelUnusedLocations.Contains(l.Key))
        .Select(l => l.Value)
        .ToList());

KnownCoordinates? barrelLocation = BarrelOfQuantumUncertaintyLocator.Locate(barrelInstructions);

Console.WriteLine($"Barrel of quantum uncertainty is located at [{barrelLocation!.Value.X},{barrelLocation!.Value.Y}]");