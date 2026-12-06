namespace Octelys.AdventOfCode.RhythmicFactory.Handlers;

public sealed class MultiplyButton(
    long input
) : Button
{
    public override long Execute(long screen)
    {
        var newScreenValue = (screen * input).ToString();
        
        return ExceedsLimits(newScreenValue) ? screen : long.Parse(newScreenValue);
    }
    
    public override string ToString()
    {
        return $"* {input}";
    }
}