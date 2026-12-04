using System.Reflection;
using Octelys.AdventOfCode.FoggyForest.Entities;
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
Forest forest = await forestReader.GetForestAsync(inputStream);

var squaresCount = SquaresFinder.Count(forest);

//  267590 too high.
//  224890 too high.
Console.WriteLine($"Part 2: Squares found is {squaresCount}");
