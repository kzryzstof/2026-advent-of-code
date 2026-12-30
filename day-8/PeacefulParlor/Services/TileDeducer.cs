using Octelys.AdventOfCode.PeacefulParlor.Entities;

namespace Octelys.AdventOfCode.PeacefulParlor.Services;

public static class TileDeducer
{
    private enum TileDirection
    {
        Above,
        Below,
        Left,
        Right
    }
    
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

        if (connectingTilesCount < 2)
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

    private static char FindConnectableTile(ICollection<TileDirection> availableTiles)
    {
        if (availableTiles.Any(t => t == TileDirection.Above))
        {
            if (availableTiles.Any(t => t == TileDirection.Left))
            {
                return Tiles.AboveLeft;
            }

            if (availableTiles.Any(t => t == TileDirection.Below))
            {
                return Tiles.Vertical;
            }

            if (availableTiles.Any(t => t == TileDirection.Right))
            {
                return Tiles.AboveRight;
            }
        }
        
        if (availableTiles.Any(t => t == TileDirection.Right))
        {
            if (availableTiles.Any(t => t == TileDirection.Below))
            {
                return Tiles.BelowRight;
            }

            if (availableTiles.Any(t => t == TileDirection.Left))
            {
                return Tiles.Horizontal;
            }
        }
        
        if (availableTiles.Any(t => t == TileDirection.Below))
        {
            if (availableTiles.Any(t => t == TileDirection.Left))
            {
                return Tiles.BelowLeft;
            }
        }
        
        return Tiles.None;
    }
    
    private static char FindConnectingTile(
        Circuit circuit,
        uint row,
        uint column)
    {
        //  Finds all the undamaged tiles around the current tile.
        (bool knownTilesConnect, char newTile) = TryConnectKnownTiles(circuit, row, column);
        
        if (knownTilesConnect)
        {
            return newTile;
        }

        (bool damagedTilesConnect, newTile) = TryConnectDamagedTiles(circuit, row, column);
        
        if (damagedTilesConnect)
        {
            return newTile;
        }

        return Tiles.None;
    }

    private static (bool, char) TryConnectKnownTiles(
        Circuit circuit,
        uint row,
        uint column)
    {
        Dictionary<TileDirection, bool?> connectedTiles = [];
        
        connectedTiles.Add(TileDirection.Above, row == 0 ? null : CanConnectAboveTile(circuit[row - 1, column]));
        connectedTiles.Add(TileDirection.Right, column == circuit.Width - 1 ? null : CanConnectRightTile(circuit[row, column + 1]));
        connectedTiles.Add(TileDirection.Left, column == 0 ? null : CanConnectLeftTile(circuit[row, column - 1]));
        connectedTiles.Add(TileDirection.Below, row == circuit.Height - 1 ? null : CanConnectBelowTile(circuit[row + 1, column]));

        //  Finds out if we can connect 2 undamaged tiles.
        var undamagedTiles = connectedTiles
            .Where(connectedTile => connectedTile.Value == true)
            .ToList();

        if (undamagedTiles.Count >= 2)
        {
            var tile = FindConnectableTile([.. undamagedTiles.Select(connectedTile => connectedTile.Key)]);

            if (tile != Tiles.None)
            {
                return (true, tile);
            }
        }

        return (false, Tiles.None);
    }
    
    private static (bool, char) TryConnectDamagedTiles(
        Circuit circuit,
        uint row,
        uint column)
    {
        Dictionary<TileDirection, bool?> connectedTiles = [];
        
        connectedTiles[TileDirection.Above] = row == 0 ? null : CanConnectAboveTile(circuit[row - 1, column], true);
        connectedTiles[TileDirection.Right] = column == circuit.Width - 1 ? null : CanConnectRightTile(circuit[row, column + 1], true);
        connectedTiles[TileDirection.Left] = column == 0 ? null : CanConnectLeftTile(circuit[row, column - 1], true);
        connectedTiles[TileDirection.Below] = row == circuit.Height - 1 ? null : CanConnectBelowTile(circuit[row + 1, column], true);
        
        //  Finds out if we can connect 2 undamaged tiles.
        var includingDamagedTiles = connectedTiles
            .Where(connectedTile => connectedTile.Value == true)
            .ToList();

        if (includingDamagedTiles.Count > 2)
        {
            //  Too many tiles to connect, we can't deduce the tile.
            return (false, Tiles.None);
        }

        //  Starts from the above tile.
        
        if (row > 0 && CanConnectAboveTile(circuit[row - 1, column], true))
        {
            
            if (column > 0 && CanConnectLeftTile(circuit[row, column - 1], true))
            {
                return (true, Tiles.AboveLeft);
            }
        
            if (row < circuit.Height - 1 && CanConnectBelowTile(circuit[row + 1, column], true))
            {
                return (true, Tiles.Vertical);
            }
        
            if (column < circuit.Width - 1 && CanConnectRightTile(circuit[row, column + 1], true))
            {
                return (true, Tiles.AboveRight);
            }
        }
        
        //  Move on to the right tile.
        if (column < circuit.Width - 1 && CanConnectRightTile(circuit[row, column + 1], true))
        {
            if (row < circuit.Height - 1 && CanConnectBelowTile(circuit[row + 1, column], true))
            {
                return (true, Tiles.BelowRight);
            }
        
            if (column > 0 && CanConnectLeftTile(circuit[row, column - 1], true))
            {
                return (true, Tiles.Horizontal);
            }
        }
        
        //  Move on to the below tile.
        if (row < circuit.Height - 1 && CanConnectBelowTile(circuit[row + 1, column], true))
        {
            if (column > 0 && CanConnectLeftTile(circuit[row, column - 1], true))
            {
                return (true, Tiles.BelowLeft);
            }
        }

        return (false, Tiles.None);
    }

    private static bool CanConnectAboveTile(char tile, bool includeDamaged = false)
    {
        if (!includeDamaged)
        {
            return tile is Tiles.Vertical or Tiles.BelowRight or Tiles.BelowLeft;
        }
        
        return tile is Tiles.Vertical or Tiles.BelowRight or Tiles.BelowLeft or Tiles.Damaged;
    }
    
    private static bool CanConnectBelowTile(char tile, bool includeDamaged = false)
    {
        if (!includeDamaged)
        {
            return tile is Tiles.Vertical or Tiles.AboveRight or Tiles.AboveLeft;
        }
        
        return tile is Tiles.Vertical or Tiles.AboveRight or Tiles.AboveLeft or Tiles.Damaged;
    }
    
    private static bool CanConnectLeftTile(char tile, bool includeDamaged = false)
    {
        if (!includeDamaged)
        {
            return tile is Tiles.Horizontal or Tiles.BelowRight or Tiles.AboveRight;
        }

        return tile is Tiles.Horizontal or Tiles.BelowRight or Tiles.AboveRight or Tiles.Damaged;
    }
    
    private static bool CanConnectRightTile(char tile, bool includeDamaged = false)
    {
        if (!includeDamaged)
        {
            return tile is Tiles.Horizontal or Tiles.BelowLeft or Tiles.AboveLeft;
        }
        
        return tile is Tiles.Horizontal or Tiles.BelowLeft or Tiles.AboveLeft or Tiles.Damaged;
    }
}