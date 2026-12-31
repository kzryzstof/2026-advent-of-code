namespace Octelys.AdventOfCode.WordPass.Entities;

public readonly record struct Parameters
(
    string Seed,
    uint PasswordStart,
    uint PasswordLength
);