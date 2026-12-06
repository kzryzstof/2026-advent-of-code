namespace Octelys.AdventOfCode.RhythmicFactory.Handlers;

public sealed class ReplaceAction(
    long from,
    long to
) : IAction
{
    public long Execute(long screen)
    {
        return long.Parse(screen.ToString().Replace(from.ToString(), to.ToString()));
    }
}