namespace Octelys.AdventOfCode.RhythmicFactory.Handlers;

public sealed class MultiplyAction(
    long input
) : IAction
{
    public long Execute(long screen)
    {
        return screen * input;
    }
}