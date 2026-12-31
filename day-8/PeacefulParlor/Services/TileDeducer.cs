using Octelys.AdventOfCode.PeacefulParlor.Entities;

namespace Octelys.AdventOfCode.PeacefulParlor.Services;

public static class TileDeducer
{
    public static (bool, ITile) TryDeduceTile(
        Circuit circuit, 
        uint row,
        uint column)
    {
        var currentTile = circuit[row, column];

        if (currentTile.IsNot(Tiles.Damaged))
        {
            return (false, currentTile);
        }

        (bool isCorner, ITile cornerTile) = TryDeduceCornerTile(circuit, row, column);
        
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

    public static bool TestTile(
        Circuit circuit, 
        uint row,
        uint column,
        ITile testTile)
    {
        return CanConnectKnownTiles(circuit, row, column, testTile);
    }
    
    private static (bool, ITile) TryDeduceCornerTile(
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
        uint column,
        bool includeDamaged = true)
    {
        uint count = 0;

        // Check the above tile.
        if (row > 0 && CanConnectAboveTile(circuit[row - 1, column], includeDamaged))
        {
            count++;
        }

        // Check the below tile.
        if (row < circuit.Height - 1 && CanConnectBelowTile(circuit[row + 1, column], includeDamaged))
        {
            count++;
        }

        // Check the left tile.
        if (column > 0 && CanConnectLeftTile(circuit[row, column - 1], includeDamaged))
        {
            count++;
        }

        // Check the right tile.
        if (column < circuit.Width - 1 && CanConnectRightTile(circuit[row, column + 1], includeDamaged))
        {
            count++;
        }

        return count;
    }

    private static ITile FindConnectableTile(
        ICollection<TileDirection> availableTiles)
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
    
    private static ITile FindConnectingTile(
        Circuit circuit,
        uint row,
        uint column)
    {
        //  Finds all the undamaged tiles around the current tile.
        (bool knownTilesConnect, ITile newTile) = TryConnectKnownTiles(circuit, row, column);
        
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

    private static (bool, ITile) TryConnectKnownTiles(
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

            if (tile.IsNot(Tiles.None))
            {
                return (true, tile);
            }
        }

        return (false, Tiles.None);
    }
    
    private static (bool, ITile) TryConnectDamagedTiles(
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

    private static bool CanConnectAboveTile(
        ITile tile,
        bool includeDamaged = false)
    {
        if (!includeDamaged)
        {
            return tile.IsAny(Tiles.Vertical, Tiles.BelowRight, Tiles.BelowLeft);
        }
        
        return tile.IsAny(Tiles.Vertical, Tiles.BelowRight, Tiles.BelowLeft, Tiles.Damaged);
    }
    
    private static bool CanConnectBelowTile(
        ITile tile,
        bool includeDamaged = false)
    {
        if (!includeDamaged)
        {
            return tile.IsAny(Tiles.Vertical, Tiles.AboveRight, Tiles.AboveLeft);
        }
        
        return tile.IsAny(Tiles.Vertical, Tiles.AboveRight, Tiles.AboveLeft, Tiles.Damaged);
    }
    
    private static bool CanConnectLeftTile(
        ITile tile,
        bool includeDamaged = false)
    {
        if (!includeDamaged)
        {
            return tile.IsAny(Tiles.Horizontal, Tiles.BelowRight, Tiles.AboveRight);
        }

        return tile.IsAny(Tiles.Horizontal, Tiles.BelowRight, Tiles.AboveRight, Tiles.Damaged);
    }
    
    private static bool CanConnectRightTile(
        ITile tile,
        bool includeDamaged = false)
    {
        if (!includeDamaged)
        {
            return tile.IsAny(Tiles.Horizontal, Tiles.BelowLeft, Tiles.AboveLeft);
        }
        
        return tile.IsAny(Tiles.Horizontal, Tiles.BelowLeft, Tiles.AboveLeft, Tiles.Damaged);
    }
    
    private static bool CanConnectKnownTiles(
        Circuit circuit,
        uint row,
        uint column,
        ITile testTile)
    {
        //  All tiles must be able to connect 2 other tiles.
        //  Finds out if the neighboring tiles require a connection to the current tile.
        Dictionary<TileDirection, ConnectionRequirement> neighborRequiredConnections = [];
        neighborRequiredConnections[TileDirection.Above] = row == 0 ? ConnectionRequirement.NotRequired : RequiresConnection(circuit[row - 1, column], TileDirection.Below);
        neighborRequiredConnections[TileDirection.Below] = row == circuit.Height - 1 ? ConnectionRequirement.NotRequired : RequiresConnection(circuit[row + 1, column], TileDirection.Above);
        neighborRequiredConnections[TileDirection.Left] = column == 0 ? ConnectionRequirement.NotRequired : RequiresConnection(circuit[row, column - 1], TileDirection.Right);
        neighborRequiredConnections[TileDirection.Right] = column == circuit.Width - 1 ? ConnectionRequirement.NotRequired : RequiresConnection(circuit[row, column + 1], TileDirection.Left);
        
        //  Finds out if the neighboring tiles can connect to the current tile.
        if (!TileConnections.Required.TryGetValue(testTile, out var testTileRequiredConnections))
        {
            throw new ArgumentException("TileConnections.Required does not contain the required connections for the test tile.");
        }
        
        //  Make sure the tile can actually connect the neighboring tiles.
        bool tileRequirementsFulfilled = testTileRequiredConnections
            .All(requiredConnection => neighborRequiredConnections[requiredConnection] == ConnectionRequirement.Required || neighborRequiredConnections[requiredConnection] == ConnectionRequirement.Unknown);

        //  We must also honor the neighboring tiles' requirements.
        bool neighborRequirementsFulfilled = neighborRequiredConnections
            .All(neighborRequirement => neighborRequirement.Value != ConnectionRequirement.Required || testTileRequiredConnections.Contains(neighborRequirement.Key));
        
        return tileRequirementsFulfilled && neighborRequirementsFulfilled;
    }
    
    private static ConnectionRequirement RequiresConnection(
        ITile tile,
        TileDirection direction)
    {
        if (tile.Is(Tiles.Obstruction))
        {
            return ConnectionRequirement.NotRequired;
        }
        
        return tile.GetRequiredConnection(direction);
    }
    
    private static bool CanConnectAboveTile(
        ITile testTile,
        ITile tile)
    {
        return IsAllowedNeighbour(testTile, TileDirection.Above, tile);
    }
    
    private static bool CanConnectBelowTile(
        ITile testTile,
        ITile tile)
    {
        return IsAllowedNeighbour(testTile, TileDirection.Below, tile);
    }
    
    private static bool CanConnectLeftTile(
        ITile testTile,
        ITile tile)
    {
        return IsAllowedNeighbour(testTile, TileDirection.Left, tile);
    }
    
    private static bool CanConnectRightTile(
        ITile testTile,
        ITile tile)
    {
        return IsAllowedNeighbour(testTile, TileDirection.Right, tile);
    }
    
    private static bool IsAllowedNeighbour(
        ITile testTile,
        TileDirection direction,
        ITile tile)
    {
        if (tile is DamagedTile)
        {
            return true;
        }

        return TileConnections.Allowed.TryGetValue(testTile, out var sides)
               && sides.TryGetValue(direction, out var allowedTiles)
               && allowedTiles.Contains(tile);
    }
}