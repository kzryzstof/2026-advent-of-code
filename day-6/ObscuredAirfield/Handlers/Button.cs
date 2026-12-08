namespace Octelys.AdventOfCode.ObscuredAirfield.Handlers;

public abstract class Button : IButton
{
    public abstract long Press(long screen);

    protected static bool ExceedsLimits(string screen)
    {
        return screen.Length > 4;
    }
}