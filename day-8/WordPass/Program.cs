using Octelys.AdventOfCode.WordPass.Entities;
using Octelys.AdventOfCode.WordPass.Services;

Parameters parameters = new Parameters("hqrnpjkg", 1244, 16);

var password = PasswordGenerator.Generate(parameters);

Console.WriteLine($"The password is '{password}'");

