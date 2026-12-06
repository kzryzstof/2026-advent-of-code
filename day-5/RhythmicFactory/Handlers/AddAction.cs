namespace Octelys.AdventOfCode.RhythmicFactory.Handlers;

public sealed class AddAction(
    long input
) : IAction
{
    public long Execute(long screen)
    {
        return long.Parse($"{screen}{input}");
    }
}