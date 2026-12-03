namespace Octelys.AdventOfCode.FoggyForest.Entities;

public readonly record struct Coordinates
(
    int X,
    int Y
)
{
    public Coordinates TopRightCorner(int width)    
    {
        return new Coordinates(X + width, Y);
    }
    
    public Coordinates BottomRightCorner(int width)     
    {
        return new Coordinates(X + width, Y + width);
    }
    
    public Coordinates BottomLeftCorner(int width)     
    {
        return new Coordinates(X, Y + width);
    }
}