namespace Octelys.AdventOfCode.WordPass.Entities;

public readonly record struct Parameters
(
    string Seed,
    long PasswordStart,
    long PasswordLength
);