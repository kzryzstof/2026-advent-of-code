using Octelys.AdventOfCode.PeacefulParlor.Entities;

namespace Octelys.AdventOfCode.PeacefulParlor.Services;

public readonly record struct KnownTile(
    char Value
) : ITile
{
    public char Symbol { get; } = Value;
    
    public static implicit operator KnownTile(char tile) => new (tile);

    public bool IsDamaged => Is(Tiles.Damaged);

    public bool IsObstacle => Is(Tiles.Obstacle);
    
    public bool Is(ITile tile)
    {
        return tile is KnownTile knownTile && knownTile.Value == Value;
    }

    public bool IsNot(ITile tile)
    {
        return !Is(tile);
    }

    public bool IsAny(params ITile[] tile)
    {
        return tile.Any(Is);
    }

    public ConnectionRequirement GetRequiredConnection(TileDirection direction)
    {
        if (!TileConnections.Required.TryGetValue(this, out var tileRequiredConnections))
        {
            throw new ArgumentException(
                "TileConnections.Required does not contain the required connections for the test tile.");
        }

        return tileRequiredConnections.Contains(direction)
            ? ConnectionRequirement.Required
            : ConnectionRequirement.NotRequired;
    }

    public override string ToString()
    {
        return Symbol.ToString();
    }

    public bool CanConnectVertically()
    {
        return IsNot(Tiles.Damaged)
            && IsNot(Tiles.Obstacle)
            && IsNot(Tiles.Horizontal);
    }
    
    public bool CanConnectHorizontally()
    {
        return IsNot(Tiles.Damaged)
            && IsNot(Tiles.Obstacle)
            && IsNot(Tiles.Vertical);
    }
}