namespace Octelys.AdventOfCode.FoggyForest.Entities;

public sealed class Square
{
    private readonly List<Coordinates> _coordinates;
    
    public Square(
        Coordinates topLeftPosition,
        Coordinates topRightPosition,
        Coordinates bottomRightPosition,
        Coordinates bottomLeftPosition)
    {
        _coordinates = new List<Coordinates>
        {
            topLeftPosition,
            topRightPosition,
            bottomRightPosition,
            bottomLeftPosition
        };
    }

    public override bool Equals(object? obj)
    {
        Square? otherSquare = obj as Square;

        if (otherSquare is null)
        {
            return false;
        }

        if (ReferenceEquals(this, otherSquare))
        {
            return true;
        }

        return _coordinates.All(tree => otherSquare._coordinates.Contains(tree)) &&
               otherSquare._coordinates.All(tree => _coordinates.Contains(tree));
    }
}