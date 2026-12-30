using Octelys.AdventOfCode.PeacefulParlor.Entities;

namespace Octelys.AdventOfCode.PeacefulParlor.Services;

public static class TraceDeducer
{
    public static (bool, ITile) TryDeduceTrace(
        Circuit circuit, 
        uint row,
        uint column)
    {
        var currentTile = circuit[row, column];

        if (!currentTile.Is(Tiles.Damaged) || IsCorner(circuit, row, column))
        {
            return (false, currentTile);
        }

        if (IsVerticalTrace(circuit, row, column))
        {
            return (true, (KnownTile)Tiles.Vertical);
        }

        if (IsHorizontalTrace(circuit, row, column))
        {
            return (true, (KnownTile)Tiles.Horizontal);
        }

        return (false, (KnownTile)Tiles.None);
    }

    private static bool IsCorner(
        Circuit circuit,
        uint row,
        uint column)
    {
        if (row == 0 && column == 0)
        {
            return true;
        }
        
        if (row == 0 && column == circuit.Width - 1)
        {
            return true;
        }
        
        if (row == circuit.Height - 1 && column == 0)
        {
            return true;
        }
        
        if (row == circuit.Height - 1 && column == circuit.Width - 1)
        {
            return true;
        }

        return false;
    }
    
    private static bool IsVerticalTrace(
        Circuit circuit,
        uint row,
        uint column)
    {
        if (row == 0 || row == circuit.Height - 1)
        {
            return false;
        }

        ITile aboveTile = circuit[row - 1, column];
        ITile belowTile = circuit[row + 1, column];

        bool isAboveTileValid = aboveTile.CanConnectVertically() && aboveTile.IsAny(Tiles.BelowRight, Tiles.BelowLeft);
        bool isBelowTileValid = belowTile.CanConnectVertically() && belowTile.IsAny(Tiles.AboveRight, Tiles.AboveLeft);

        if (isAboveTileValid && isBelowTileValid)
        {
            return true;
        }

        return false;
    }
    
    private static bool IsHorizontalTrace(
        Circuit circuit,
        uint row,
        uint column)
    {
        if (column == 0 || column == circuit.Width - 1)
        {
            return false;
        }

        var leftTile = circuit[row, column - 1];
        var rightTile = circuit[row, column + 1];

        bool isLeftTileValid = leftTile.CanConnectHorizontally() && leftTile.IsAny(Tiles.BelowRight, Tiles.AboveRight);
        bool isRightTileValid = rightTile.CanConnectHorizontally() && rightTile.IsAny(Tiles.BelowLeft, Tiles.AboveLeft);

        if (isLeftTileValid && isRightTileValid)
        {
            return true;
        }

        return false;
    }
}