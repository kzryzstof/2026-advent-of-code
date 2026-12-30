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
        
        var connectingTilesCount = CountConnectingTiles(circuit, row, column);

        if (connectingTilesCount != 2)
        {
            return (false, Tiles.None);
        }
        
        var connectingTile = FindConnectingTile(circuit, row, column);

        if (connectingTile == Tiles.None)
        {
            return (false, Tiles.None);
        }

        return (true, connectingTile);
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
    
    private static uint CountConnectingTiles(
        Circuit circuit,
        uint row,
        uint column)
    {
        uint count = 0;

        // Check the above tile.
        if (row > 0 && circuit[row - 1, column] is Tiles.Vertical or Tiles.BelowRight or Tiles.BelowLeft or Tiles.Damaged)
        {
            count++;
        }

        // Check the below tile.
        if (row < circuit.Height - 1 && circuit[row + 1, column] is Tiles.Vertical or Tiles.AboveRight or Tiles.AboveLeft or Tiles.Damaged)
        {
            count++;
        }

        // Check the left tile.
        if (column > 0 && circuit[row, column - 1] is Tiles.Horizontal or Tiles.BelowRight or Tiles.AboveRight or Tiles.Damaged)
        {
            count++;
        }

        // Check the right tile.
        if (column < circuit.Width - 1 && circuit[row, column + 1] is Tiles.Horizontal or Tiles.BelowLeft or Tiles.AboveLeft or Tiles.Damaged)
        {
            count++;
        }

        return count;
    }
    
    private static char FindConnectingTile(
        Circuit circuit,
        uint row,
        uint column)
    {
        //  Starts from the above tile.
        if (row > 0 && CanConnectAboveTile(circuit[row - 1, column]))
        {
            if (column > 0 && CanConnectLeftTile(circuit[row, column - 1]))
            {
                return Tiles.AboveLeft;
            }

            if (row < circuit.Height - 1 && CanConnectBelowTile(circuit[row + 1, column]))
            {
                return Tiles.Vertical;
            }

            if (column < circuit.Width - 1 && CanConnectRightTile(circuit[row, column + 1]))
            {
                return Tiles.AboveRight;
            }
        }
        
        //  Move on to the right tile.
        if (column < circuit.Width - 1 && CanConnectRightTile(circuit[row, column + 1]))
        {
            if (row < circuit.Height - 1 && CanConnectBelowTile(circuit[row + 1, column]))
            {
                return Tiles.BelowRight;
            }

            if (column > 0 && CanConnectLeftTile(circuit[row, column - 1]))
            {
                return Tiles.Horizontal;
            }
        }
        
        //  Move on to the below tile.
        if (row < circuit.Height - 1 && CanConnectBelowTile(circuit[row + 1, column]))
        {
            if (column > 0 && CanConnectLeftTile(circuit[row, column - 1]))
            {
                return Tiles.BelowLeft;
            }
        }

        return Tiles.None;
    }
    
    private static bool CanConnectAboveTile(char tile)
    {
        return tile is Tiles.Vertical or Tiles.BelowRight or Tiles.BelowLeft or Tiles.Damaged;
    }
    
    private static bool CanConnectBelowTile(char tile)
    {
        return tile is Tiles.Vertical or Tiles.AboveRight or Tiles.AboveLeft or Tiles.Damaged;
    }
    
    private static bool CanConnectLeftTile(char tile)
    {
        return tile is Tiles.Horizontal or Tiles.BelowRight or Tiles.AboveRight or Tiles.Damaged;
    }
    
    private static bool CanConnectRightTile(char tile)
    {
        return tile is Tiles.Horizontal or Tiles.BelowLeft or Tiles.AboveLeft or Tiles.Damaged;
    }
}