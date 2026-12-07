using System.Reflection;
using Octelys.AdventOfCode.RhythmicFactory.IO;
using Octelys.AdventOfCode.RhythmicFactory.Services;

Stream? inputStream = Assembly
    .GetExecutingAssembly()
    .GetManifestResourceStream("Octelys.AdventOfCode.ObscuredAirfield.Resources.input.txt");

if (inputStream is null)
{
    Console.WriteLine("Input stream is null");
    return;
}

var actions = await ButtonsReader.ReadAsync(inputStream);

var combinations = ReachableScreensFinder.FindReachableScreens(actions);

var total = combinations.Sum();

Console.WriteLine($"Total: {total}");