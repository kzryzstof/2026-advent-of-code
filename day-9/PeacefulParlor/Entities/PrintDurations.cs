using Octelys.AdventOfCode.PeacefulParlor.Services;

namespace Octelys.AdventOfCode.PeacefulParlor.Entities;

public static class PrintDurations
{
    public static readonly Dictionary<ITile, int> Durations = new()
    {
        { Tiles.Vertical, 2 },
        { Tiles.Horizontal, 3 },
        { Tiles.BelowRight, 5 },
        { Tiles.BelowLeft, 7 },
        { Tiles.AboveRight, 11 },
        { Tiles.AboveLeft, 13 }
    };

    public static long Compute(
        Circuit circuit,
        uint row,
        uint column)
    {
        var tile = circuit[row, column];

        if (!Durations.TryGetValue(tile, out var baseDuration))
        {
            return 0;
        }

        return baseDuration * GetPositionFactor(row, column);
    }
    
    private static long GetPositionFactor(
        uint row,
        uint column)
    {
        var verticalFactor = row;

        var horizontalFactor = 1000 * column;

        return 1 + verticalFactor + horizontalFactor;
    }
}