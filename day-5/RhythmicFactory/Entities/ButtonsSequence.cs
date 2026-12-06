using Octelys.AdventOfCode.RhythmicFactory.Handlers;

namespace Octelys.AdventOfCode.RhythmicFactory.Entities;

public readonly record struct ButtonsSequence(
    long Screen,
    IReadOnlyList<IAction> Actions
);