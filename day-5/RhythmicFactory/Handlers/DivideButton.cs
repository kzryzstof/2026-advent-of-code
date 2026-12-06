namespace Octelys.AdventOfCode.RhythmicFactory.Handlers;

public sealed class DivideButton(
    long input
) : Button
{
    public override long Execute(long screen)
    {
        return (long)Math.Floor((double)screen / input);
    }
    
    public override string ToString()
    {
        return $"/ {input}";
    }
}