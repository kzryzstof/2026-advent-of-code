namespace Octelys.AdventOfCode.FoggyForest.Entities;

public readonly record struct Coordinates
(
    int X,
    int Y
)
{
    public Coordinates TopRightCorner(Direction direction)
    {
        return new Coordinates(X + direction.OffsetX, Y + direction.OffsetY);
    }

    public Coordinates BottomRightCorner(Direction direction)
    {
        return new Coordinates(X + direction.OffsetX, Y + direction.OffsetY);
    }
    
    public Coordinates BottomLeftCorner(Direction direction)     
    {
        return new Coordinates(X + direction.OffsetX, Y + direction.OffsetY);
    }
}