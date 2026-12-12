namespace Octelys.AdventOfCode.LavaFlows.Entities;

public readonly record struct KnownCoordinates
(
    long X,
    long Y
) : ICoordinates
{
    public bool References(string locationId)
    {
        return false;
    }
    
    public ICoordinates Resolve(Instructions instructions, int depth = 0)
    {
        Console.WriteLine($"{new string(' ', depth)} Resolving known coordinates [{X},{Y}]");

        return new KnownCoordinates(X, Y);
    }
    
    public override string ToString()
    {
        return $"[{X},{Y}]";
    }
}
