namespace Octelys.AdventOfCode.FoggyForest.Entities;

public sealed class Forest(
    int width,
    int height,
    IReadOnlyList<Tree> trees)
{
    public int Width { get; } = width;
    public int Height { get; } = height;

    public IReadOnlyList<Tree> Trees { get; } = trees;

    public bool IsTreeAt(Coordinates position)
    {
        return Trees.Any(tree => tree.Position.X == position.X && tree.Position.Y == position.Y);
    }
    
    public bool IsIn(Coordinates position)
    {
        return position.X >= 0 && position.X < Width && position.Y >= 0 && position.Y < Height;
    }
}