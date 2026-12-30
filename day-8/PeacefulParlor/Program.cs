using System.Reflection;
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

var circuit = await CircuitReader.ReadAsync(inputStream);

CircuitRepairer.Repair(circuit);

CircuitRepairer.CloseLoop(circuit);

long duration = Printer.Print(circuit);

Console.WriteLine($"The total duration is {duration} milliseconds.");

