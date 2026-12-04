namespace Octelys.AdventOfCode.PerilousPier.Entities;

public readonly record struct Vector
(
    int X,
    int Y
)
{
    public Vector Rotate90Degrees()    
    {
        return new Vector(-Y, X);
    }
}