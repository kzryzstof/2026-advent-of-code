using System.Reflection;
using Octelys.AdventOfCode.PerilousPier.Entities;
using Octelys.AdventOfCode.PerilousPier.IO;
using Octelys.AdventOfCode.PerilousPier.Services;

Stream? inputStream = Assembly
    .GetExecutingAssembly()
    .GetManifestResourceStream("Octelys.AdventOfCode.PerilousPier.Resources.input.txt");

if (inputStream is null)
{
    Console.WriteLine("Input stream is null");
    return;
}

var forestReader = new InstructionsReader();
Forest forest = await forestReader.GetForestAsync(inputStream);

var squaresCount = SquaresFinder.Count(forest);

Console.WriteLine($"Squares found is {squaresCount:N0}      ");
