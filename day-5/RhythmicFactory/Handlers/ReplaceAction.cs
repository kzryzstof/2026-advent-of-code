namespace Octelys.AdventOfCode.RhythmicFactory.Handlers;

public sealed class ReplaceAction : IAction
{
    private long _a;
    private long _b;

    public ReplaceAction(
        long a,
        long b)
    {
        _a = a;
        _b = b;
    }
    
    public long Execute(long screen)
    {
        return long.Parse(screen.ToString().Replace(_a.ToString(), _b.ToString()));
    }
}