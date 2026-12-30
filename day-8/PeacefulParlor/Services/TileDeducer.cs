using Octelys.AdventOfCode.PeacefulParlor.Entities;

namespace Octelys.AdventOfCode.PeacefulParlor.Services;

public static class TileDeducer
{
    public static (bool, char) TryDeduceTile(
        Circuit circuit, 
        uint row,
        uint column)
    {
        var currentTile = circuit[row, column];

        if (currentTile != Tiles.Damaged)
        {
            return (false, currentTile);
        }

        (bool isCorner, char cornerTile) = TryDeduceCornerTile(circuit, row, column);
        
        if (isCorner)
        {
            return (true, cornerTile);
        }

        return (false, Tiles.None);
    }

    private static (bool, char) TryDeduceCornerTile(
        Circuit circuit,
        uint row,
        uint column)
    {
        if (row == 0 && column == 0)
        {
            return (true, Tiles.BelowRight);
        }
        
        if (row == 0 && column == circuit.Width - 1)
        {
            return (true, Tiles.BelowLeft);
        }
        
        if (row == circuit.Height - 1 && column == 0)
        {
            return (true, Tiles.AboveRight);
        }
        
        if (row == circuit.Height - 1 && column == circuit.Width - 1)
        {
            return (true, Tiles.AboveLeft);
        }

        return (false, Tiles.None);
    }
}