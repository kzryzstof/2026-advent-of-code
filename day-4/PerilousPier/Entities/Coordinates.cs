namespace Octelys.AdventOfCode.PerilousPier.Entities;

public readonly record struct Coordinates
(
    int X,
    int Y
)
{
    public static Vector operator -(Coordinates left, Coordinates right)
    {
        return new Vector(left.X - right.X, left.Y - right.Y);
    }

    public Coordinates ToBottomRightCorner(Vector vector)
    {
        return new Coordinates(X + vector.X, Y + vector.Y);
    }
    
    public Coordinates ToBottomLeftCorner(Vector vector)     
    {
        return new Coordinates(X + vector.X, Y + vector.Y);
    }
}