using Octelys.AdventOfCode.WordPass.Entities;
using Octelys.AdventOfCode.WordPass.Services;

Parameters parameters = new Parameters("hqrnpjkg", 100_000_000_000_000 + 1_244, 16);

var password = PasswordGenerator.Generate(parameters);

Console.WriteLine($"The password is '{password}'");

