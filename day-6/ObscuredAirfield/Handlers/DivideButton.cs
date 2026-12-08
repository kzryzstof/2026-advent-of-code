namespace Octelys.AdventOfCode.ObscuredAirfield.Handlers;

public sealed class DivideButton(
    long input
) : Button
{
    public override long Press(long screen)
    {
        return (long)Math.Floor((double)screen / input);
    }
    
    public override string ToString()
    {
        return $"[/ {input}]";
    }
}