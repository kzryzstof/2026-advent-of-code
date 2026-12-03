using System.Reflection;
using Octelys.AdventOfCode.FulminatingFarmland.IO;
using Octelys.AdventOfCode.FulminatingFarmland.Services;

Stream? inputStream = Assembly
    .GetExecutingAssembly()
    .GetManifestResourceStream("Octelys.AdventOfCode.FulminatingFarmland.Resources.input.txt");

if (inputStream is null)
{
    Console.WriteLine("Input stream is null");
    return;
}

var instructionsReader = new InstructionsReader();
var instructions = await instructionsReader.GetInstructionsAsync(inputStream);

var distance = ProgramRunner.Run(instructions);

Console.WriteLine($"Part 1: Distance is {distance}");

var optimizedInstructions = ProgramRunner.Optimize(instructions);
var optimizedDistance = ProgramRunner.Run(optimizedInstructions);

Console.WriteLine($"Part 2: Longest distance is {optimizedDistance}");
