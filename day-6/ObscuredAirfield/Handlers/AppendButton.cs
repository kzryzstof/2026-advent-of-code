namespace Octelys.AdventOfCode.ObscuredAirfield.Handlers;

public sealed class AppendButton(
    long input
) : Button
{
    public override long Press(long screen)
    {
        var newScreenValue = $"{screen}{input}";
        
        return ExceedsLimits(newScreenValue) ? screen : long.Parse($"{screen}{input}");
    }
    
    public override string ToString()
    {
        return $"[+{input}]";
    }
}