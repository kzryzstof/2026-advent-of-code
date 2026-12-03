using System.Reflection;
using Octelys.AdventOfCode.FoggyForest.IO;
using Octelys.AdventOfCode.FoggyForest.Services;

Stream? inputStream = Assembly
    .GetExecutingAssembly()
    .GetManifestResourceStream("Octelys.AdventOfCode.FoggyForest.Resources.input.txt");

if (inputStream is null)
{
    Console.WriteLine("Input stream is null");
    return;
}

var forestReader = new ForestReader();
var forest = await forestReader.GetInstructionsAsync(inputStream);

var distance = SquaresFinder.Count(instructions);

Console.WriteLine($"Part 1: Distance is {distance}");

var optimizedInstructions = SquaresFinder.Optimize(instructions);
var optimizedDistance = SquaresFinder.Count(optimizedInstructions);

Console.WriteLine($"Part 2: Longest distance is {optimizedDistance}");
