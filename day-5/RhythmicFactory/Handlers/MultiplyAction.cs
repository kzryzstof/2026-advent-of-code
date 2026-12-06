namespace Octelys.AdventOfCode.RhythmicFactory.Handlers;

public sealed class MultiplyAction : IAction
{
    private long _a;
    
    public MultiplyAction(long a)
    {
        _a = a;
    }
    
    public long Execute(long screen)
    {
        return (long)Math.Floor((double)screen / _a);
    }
}