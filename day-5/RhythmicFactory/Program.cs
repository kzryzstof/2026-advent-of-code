using System.Reflection;
using Octelys.AdventOfCode.PerilousPier.IO;
using Octelys.AdventOfCode.PerilousPier.Services;

Stream? inputStream = Assembly
    .GetExecutingAssembly()
    .GetManifestResourceStream("Octelys.AdventOfCode.RhythmicFactory.Resources.input.txt");

if (inputStream is null)
{
    Console.WriteLine("Input stream is null");
    return;
}

long totalCost = 0;

await foreach(var instruction in InstructionsReader.ReadAsync(inputStream))
{
    var actualInstruction = InstructionsSolver.Solve(instruction);
    
    totalCost += actualInstruction.Length;
    
    Console.WriteLine($"Barcode {instruction} -> Instruction: {actualInstruction}      (Cost = {actualInstruction.Length})");
}

Console.WriteLine($"Total cost is {totalCost:N0}      ");
