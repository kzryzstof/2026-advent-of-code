using Octelys.AdventOfCode.PeacefulParlor.Services;

namespace Octelys.AdventOfCode.PeacefulParlor.Entities;

public static class Tiles
{
    public static readonly ITile None = (KnownTile)'\0';
    
    public static readonly ITile Damaged = (KnownTile)'.';
    public static readonly ITile Obstruction = (KnownTile)'#';
        
    public static readonly ITile Vertical = (KnownTile)'|';
    public static readonly ITile Horizontal = (KnownTile)'-';
        
    public static readonly ITile BelowRight = (KnownTile)'F';
    public static readonly  ITile BelowLeft = (KnownTile)'7';
    public static readonly ITile  AboveRight = (KnownTile)'L';
    public static readonly ITile AboveLeft = (KnownTile)'J';
}