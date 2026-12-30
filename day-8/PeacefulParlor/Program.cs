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

var circuit = await CircuitReader.ReadAsync(inputStream);

