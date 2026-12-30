using Octelys.AdventOfCode.PeacefulParlor.Entities;

namespace Octelys.AdventOfCode.PeacefulParlor.Services;

public static class TraceDeducer
{
    public static (bool, char) TryDeduceTrace(
        Circuit circuit, 
        uint row,
        uint column)
    {
        var currentTile = circuit[row, column];

        if (currentTile != Tiles.Damaged || IsCorner(circuit, row, column))
        {
            return (false, currentTile);
        }

        if (IsVerticalTrace(circuit, row, column))
        {
            return (true, Tiles.Vertical);
        }

        if (IsHorizontalTrace(circuit, row, column))
        {
            return (true, Tiles.Horizontal);
        }

        return (false, Tiles.None);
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

        var aboveTile = circuit[row - 1, column];
        var belowTile = circuit[row + 1, column];

        bool isAboveTileValid = CanConnectVertically(aboveTile) && aboveTile is Tiles.BelowRight or Tiles.BelowLeft;
        bool isBelowTileValid = CanConnectVertically(belowTile) && belowTile is Tiles.AboveRight or Tiles.AboveLeft;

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

        bool isLeftTileValid = CanConnectHorizontally(leftTile) && leftTile is Tiles.BelowRight or Tiles.AboveRight;
        bool isRightTileValid = CanConnectHorizontally(rightTile) && rightTile is Tiles.BelowLeft or Tiles.AboveLeft;

        if (isLeftTileValid && isRightTileValid)
        {
            return true;
        }

        return false;
    }
    
    private static bool CanConnectVertically(
        char tile)
    {
        return tile != Tiles.Damaged
               && tile != Tiles.Obstruction
               && tile != Tiles.Horizontal;
    }
    
    private static bool CanConnectHorizontally(
        char tile)
    {
        return tile != Tiles.Damaged
               && tile != Tiles.Obstruction
               && tile != Tiles.Vertical;
    }
}