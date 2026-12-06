namespace Octelys.AdventOfCode.RhythmicFactory.Handlers;

public sealed class BackspaceAction : IAction
{
    public long Execute(long screen)
    {
        var textScreen = screen.ToString();

        if (textScreen.Length <= 1) return 0;

        return long.Parse(textScreen[..^1]);
    }
}