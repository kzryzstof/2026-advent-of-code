using Octelys.AdventOfCode.PeacefulParlor.Entities;

namespace Octelys.AdventOfCode.PeacefulParlor.Services;

public static class Tiler
{
    public static char FindTile(
        Circuit circuit, 
        uint row,
        uint column)
    {
        var currentTile = circuit[row, column];

        if (currentTile != Tiles.Damaged)
        {
            return currentTile;
        }

        (bool isCorner, char cornerTile) = TryHandleCorner(circuit, row, column);
        
        if (isCorner)
        {
            return cornerTile;
        }

        return Tiles.None;
    }

    private static (bool, char) TryHandleCorner(Circuit circuit, uint row, uint column)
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