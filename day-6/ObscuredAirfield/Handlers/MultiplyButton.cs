namespace Octelys.AdventOfCode.ObscuredAirfield.Handlers;

public sealed class MultiplyButton(
    long input
) : Button
{
    public override long Press(long screen)
    {
        var newScreenValue = (screen * input).ToString();
        
        return ExceedsLimits(newScreenValue) ? screen : long.Parse(newScreenValue);
    }
    
    public override string ToString()
    {
        return $"[*{input}]";
    }
}