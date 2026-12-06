namespace Octelys.AdventOfCode.RhythmicFactory.Handlers;

public sealed class ReplaceButton(
    long from,
    long to
) : Button
{
    public override long Execute(long screen)
    {
        return long.Parse(screen.ToString().Replace(from.ToString(), to.ToString()));
    }
    
    public override string ToString()
    {
        return $"{from}->{to}";
    }
}