namespace Octelys.AdventOfCode.RhythmicFactory.Handlers;

public sealed class AddAction : IAction
{
    private long _a;
    
    public AddAction(long a)
    {
        _a = a;
    }
    
    public long Execute(long screen)
    {
        return screen + _a;
    }
}