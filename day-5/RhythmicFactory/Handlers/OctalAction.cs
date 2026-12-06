namespace Octelys.AdventOfCode.RhythmicFactory.Handlers;

public sealed class OctalAction : IAction
{
    public long Execute(long screen)
    {
        return long.Parse(Convert.ToString(screen, 8));
    }
}