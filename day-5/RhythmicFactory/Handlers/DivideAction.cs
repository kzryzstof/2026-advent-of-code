namespace Octelys.AdventOfCode.RhythmicFactory.Handlers;

public sealed class DivideAction : IAction
{
    private long _a;
    
    public DivideAction(long a)
    {
        _a = a;
    }
    
    public long Execute(long screen)
    {
        return (long)Math.Floor((double)screen / _a);
    }
}