namespace Octelys.AdventOfCode.ObscuredAirfield.Handlers;

public sealed class OctalButton : Button
{
    public override long Press(long screen)
    {
        var newScreenValue = Convert.ToString(screen, 8);

        return ExceedsLimits(newScreenValue) ? screen : long.Parse(newScreenValue);
    }
    
    public override string ToString()
    {
        return "[Oct]";
    }
}