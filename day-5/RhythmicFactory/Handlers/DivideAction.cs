namespace Octelys.AdventOfCode.RhythmicFactory.Handlers;

public sealed class DivideAction(
    long input
) : IAction
{
    public long Execute(long screen)
    {
        return (long)Math.Floor((double)screen / input);
    }
}