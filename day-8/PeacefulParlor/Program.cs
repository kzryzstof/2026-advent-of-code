using System.Reflection;
using Octelys.AdventOfCode.PeacefulParlor.Entities;
using Octelys.AdventOfCode.PeacefulParlor.Extensions;
using Octelys.AdventOfCode.PeacefulParlor.IO;
using Octelys.AdventOfCode.PeacefulParlor.Services;

Stream? inputStream = Assembly
    .GetExecutingAssembly()
    .GetManifestResourceStream("Octelys.AdventOfCode.PeacefulParlor.Resources.input.txt");

if (inputStream is null)
{
    Console.WriteLine("Input stream is null");
    return;
}

var instructions = await InstructionsReader.ReadAsync(inputStream);

var uniqueInstructions = instructions.MergeDuplicates();

var allInstructions = new Instructions([..uniqueInstructions]);

/*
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
*/
    
Console.WriteLine("--------------------------------");

//  --- 
// var barrelUnusedLocations = UnusedLocationDetector.DetectUnusedLocations(originalInstructions, Constants.BarrelOfQuantumUncertainty);
//
// var barrelInstructions = new Instructions(
//     originalInstructions
//         .Locations
//         .Where(l => !barrelUnusedLocations.Contains(l.Key))
//         .Select(l => l.Value)
//         .ToList());

KnownInstruction? barrelLocation = BarrelOfQuantumUncertaintyLocator.Locate(allInstructions);

if (barrelLocation is null)
{
    Console.WriteLine("Could not locate the barrel of quantum uncertainty");
}
else
{
    Console.WriteLine($"Barrel of quantum uncertainty is located at [{barrelLocation.X},{barrelLocation.Y}]");
}
