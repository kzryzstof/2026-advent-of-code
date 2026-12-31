using Octelys.AdventOfCode.PeacefulParlor.Services;

namespace Octelys.AdventOfCode.PeacefulParlor.Entities;

public static class TileConnections
{
    public static readonly Dictionary<ITile, List<TileDirection>> Required = new()
    {
        {
            Tiles.Vertical, [TileDirection.Above, TileDirection.Below]
        },
        {
            Tiles.Horizontal, [TileDirection.Left, TileDirection.Right]
        },
        {
            Tiles.BelowRight, [TileDirection.Right, TileDirection.Below]
        },
        {
            Tiles.BelowLeft, [ TileDirection.Left, TileDirection.Below]
        },
        {
            Tiles.AboveRight, [ TileDirection.Above, TileDirection.Right ]
        },
        {
            Tiles.AboveLeft, [ TileDirection.Above, TileDirection.Left]
        }
    };
    
    public static readonly Dictionary<ITile, Dictionary<TileDirection, List<ITile>>> Allowed = new()
    {
        {
            Tiles.Vertical, new Dictionary<TileDirection, List<ITile>>
            {
                { TileDirection.Above, [Tiles.Vertical, Tiles.BelowRight, Tiles.BelowLeft] },
                { TileDirection.Below, [Tiles.Vertical, Tiles.AboveRight, Tiles.AboveLeft] }
            }
        },
        {
            Tiles.Horizontal, new Dictionary<TileDirection, List<ITile>>
            {
                { TileDirection.Left, [Tiles.Horizontal, Tiles.BelowRight, Tiles.AboveRight] },
                { TileDirection.Right, [Tiles.Horizontal, Tiles.BelowLeft, Tiles.AboveLeft] }
            }
        },
        {
            Tiles.BelowRight, new Dictionary<TileDirection, List<ITile>>
            {
                { TileDirection.Below, [Tiles.Vertical, Tiles.AboveRight, Tiles.AboveLeft] },
                { TileDirection.Right, [Tiles.Horizontal, Tiles.BelowLeft, Tiles.AboveLeft] }
            }
        },
        {
            Tiles.BelowLeft, new Dictionary<TileDirection, List<ITile>>
            {
                { TileDirection.Below, [Tiles.Vertical, Tiles.AboveRight, Tiles.AboveLeft] },
                { TileDirection.Left, [Tiles.Horizontal, Tiles.BelowRight, Tiles.AboveRight] }
            }
        },
        {
            Tiles.AboveRight, new Dictionary<TileDirection, List<ITile>>
            {
                { TileDirection.Above, [Tiles.Vertical, Tiles.BelowRight, Tiles.BelowLeft] },
                { TileDirection.Right, [Tiles.Horizontal, Tiles.BelowLeft, Tiles.AboveLeft] }
            }
        },
        {
            Tiles.AboveLeft, new Dictionary<TileDirection, List<ITile>>
            {
                { TileDirection.Above, [Tiles.Vertical, Tiles.BelowRight, Tiles.BelowLeft] },
                { TileDirection.Left, [Tiles.Horizontal, Tiles.BelowRight, Tiles.AboveRight] }
            }
        }
    };
}