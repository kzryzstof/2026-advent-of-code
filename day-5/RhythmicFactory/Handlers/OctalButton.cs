namespace Octelys.AdventOfCode.RhythmicFactory.Handlers;

public sealed class OctalButton : Button
{
    public override long Execute(long screen)
    {
        var newScreenValue = Convert.ToString(screen, 8);

        return ExceedsLimits(newScreenValue) ? screen : long.Parse(newScreenValue);
    }
    
    public override string ToString()
    {
        return "Oct";
    }
}