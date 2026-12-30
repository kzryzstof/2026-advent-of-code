using Octelys.AdventOfCode.PeacefulParlor.Entities;

namespace Octelys.AdventOfCode.PeacefulParlor.Services;

public readonly record struct KnownTile(
    char Value
) : ITile
{
    public char Symbol { get; } = Value;
    
    public static implicit operator KnownTile(char tile) => new (tile);
    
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

    public bool CanConnectVertically()
    {
        return IsNot(Tiles.Damaged)
            && IsNot(Tiles.Obstruction)
            && IsNot(Tiles.Horizontal);
    }
    
    public bool CanConnectHorizontally()
    {
        return IsNot(Tiles.Damaged)
            && IsNot(Tiles.Obstruction)
            && IsNot(Tiles.Vertical);
    }
}