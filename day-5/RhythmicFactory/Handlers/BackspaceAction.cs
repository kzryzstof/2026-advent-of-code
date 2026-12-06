namespace Octelys.AdventOfCode.RhythmicFactory.Handlers;

public sealed class BackspaceAction : IAction
{
    public long Execute(long screen)
    {
        var textScreen = screen.ToString();
        return long.Parse(textScreen[..^1]);
    }
}