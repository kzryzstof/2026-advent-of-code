using System.Reflection;
using Octelys.AdventOfCode.DustyShed.IO;
using Octelys.AdventOfCode.DustyShed.Services;

Stream? inputStream = Assembly
    .GetExecutingAssembly()
    .GetManifestResourceStream("Octelys.AdventOfCode.DustyShed.Resources.input.txt");

if (inputStream is null)
{
    Console.WriteLine("Input stream is null");
    return;
}

var containerListReader = new ContainerListReader();
var allContainers = await containerListReader.GetContainersAsync(inputStream);

var service = new DetectionService();

var mostCommonContainers = service.FindMostCommonContainers(allContainers);
var mostCommonTotal = mostCommonContainers.Select(containerId => containerId).Aggregate(1L, (x, y) => x * y);
Console.WriteLine($"Most common is {mostCommonTotal}");

var leastCommonContainers = service.FindLeastCommonContainers(allContainers);
var leastCommonTotal = leastCommonContainers.Select(containerId => containerId).Aggregate(1L, (x, y) => x * y);
Console.WriteLine($"Least common is {leastCommonTotal}");
