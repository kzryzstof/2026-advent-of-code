namespace Octelys.AdventOfCode.FoggyForest.Entities;

public sealed class Forest
{
    private int _width;
    private int _height;

    public IReadOnlyList<Tree> Trees { get; }

    public Forest(int width, int height, IReadOnlyList<Tree> trees)
    {
        _width = width;
        _height = height;
        Trees = trees;
    }
    
    public bool IsTreeAt(Coordinates position)
    {
        return Trees.Any(tree => tree.Position.X == position.X && tree.Position.Y == position.Y);
    }
    
    public bool IsIn(Coordinates position)
    {
        return position.X >= 0 && position.X < _width && position.Y >= 0 && position.Y < _height;
    }
}