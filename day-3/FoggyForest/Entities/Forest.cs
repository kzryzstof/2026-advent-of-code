namespace Octelys.AdventOfCode.FoggyForest.Entities;

public sealed class Forest
{
    private int _width;
    private int _height;
    
    private readonly IReadOnlyList<Tree> _trees;
    
    public Forest(int width, int height, IReadOnlyList<Tree> trees)
    {
        _width = width;
        _height = height;
        _trees = trees;
    }
}