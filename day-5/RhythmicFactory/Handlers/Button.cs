namespace Octelys.AdventOfCode.RhythmicFactory.Handlers;

public abstract class Button : IButton
{
    public abstract long Execute(long screen);

    protected static bool ExceedsLimits(string screen)
    {
        return screen.Length > 4;
    }
}