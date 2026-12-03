namespace Octelys.AdventOfCode.FoggyForest.Entities;

public sealed class Direction
{
    private int _offsetX;
    private int _offsetY;

    public int OffsetX => _offsetX;
    public int OffsetY => _offsetY;
    
    private Direction(int offsetX)
    {
        _offsetX = offsetX;
        _offsetY = 0;
    }
    
    public static Direction New(int offsetX) => new (offsetX);

    public void Next()
    {
        _offsetY++;
    }
}