using Octelys.AdventOfCode.PeacefulParlor.Entities;

namespace Octelys.AdventOfCode.PeacefulParlor.Services;

public readonly record struct Location
(
    uint Row,
    uint Column
)
{
   public Location Next(TileDirection direction)
   {
       return direction switch
       {
           TileDirection.Above => new Location(Row - 1, Column),
           TileDirection.Below => new Location(Row + 1, Column),
           TileDirection.Left => new Location(Row, Column - 1),
           TileDirection.Right => new Location(Row, Column + 1),
           _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null)
       };
   }

   public override string ToString()
   {
       return $"{Row},{Column}";
   }
}

public sealed class DamagedTileState(
    Location location,
    List<ITile> candidates)
{
    public Location Location { get; } = location;

    public List<ITile> Candidates { get; } = candidates;

    public ushort CandidateIndex { get; set; } = 0;
}

public static class CircuitRepairer
{
    public static void Repair(Circuit circuit)
    {
        bool tilesRepaired;
        
        do
        {
            tilesRepaired = false;

            for (uint row = 0; row < circuit.Height; row++)
            {
                for (uint column = 0; column < circuit.Width; column++)
                {
                    (bool isTileFound, ITile newTile) = TileDeducer.TryDeduceTile(circuit, row, column);

                    if (!isTileFound)
                    {
                        continue;
                    }
                    
                    circuit[row, column] = newTile;
                    tilesRepaired = true;
                }
            }
            
            for (uint row = 0; row < circuit.Height; row++)
            {
                for (uint column = 0; column < circuit.Width; column++)
                {
                    (bool isTraceFound, ITile newTrace) = TraceDeducer.TryDeduceTrace(circuit, row, column);

                    if (!isTraceFound)
                    {
                        continue;
                    }
                
                    circuit[row, column] = newTrace;
                    tilesRepaired = true;
                }
            }
            
        } while (tilesRepaired);
    }
    
    public static Circuit CloseLoop(Circuit initialCircuit)
    {
        Circuit circuit = InitializeCandidateTiles(initialCircuit);

        FindBestCandidates(circuit);

        var damagedTilesStatus = BuildDamagedTilesStatus(circuit);

        return FindLoop(circuit, damagedTilesStatus);
    }

    private static List<DamagedTileState> BuildDamagedTilesStatus(Circuit circuit)
    {
        List<DamagedTileState> damagedTilesStatus = [];

        for (uint row =0; row < circuit.Tiles.Count; row++)
        {
            for (uint column = 0; column < circuit.Tiles[(int)row].Count; column++)
            {
                if (circuit[row, column].IsNot(Tiles.Damaged))
                {
                    continue;
                }

                var damagedTile = (DamagedTile)circuit[row, column];
                
                damagedTilesStatus.Add
                (
                    new DamagedTileState(
                        new Location(row,column),
                        damagedTile.Values)
                );
            }
        }

        return damagedTilesStatus;
    }

    private static void FindBestCandidates(Circuit circuit)
    {
        bool progressMade;

        do
        {
            progressMade = false;

            for (uint row = 0; row < circuit.Height; row++)
            {
                for (uint column = 0; column < circuit.Width; column++)
                {
                    if (circuit[row,column] is KnownTile)
                    {
                        continue;
                    }
                    
                    var damagedTile = (DamagedTile)circuit[row,column];

                    List<ITile> latestCandidateValues = [];
                    
                    foreach (ITile tile in damagedTile.Values)
                    {
                        bool canConnect = TileDeducer.TestTile(circuit, row, column, tile);

                        if (canConnect)
                        {
                            latestCandidateValues.Add(tile);    
                        }
                    }

                    if (latestCandidateValues.Count != 0)
                    {
                        if (latestCandidateValues.Count == 1)
                        {
                            circuit[row, column] = latestCandidateValues[0];
                            progressMade = true;
                        }
                        else
                        {
                            var previousDamagedTile = (DamagedTile)circuit[row, column];
                            circuit[row, column] = new DamagedTile(latestCandidateValues);
                            progressMade = previousDamagedTile.Values.Count != latestCandidateValues.Count;
                        }
                    }
                }
            }
            
        } while (progressMade);
    }

    private static Circuit FindLoop(Circuit circuit, IReadOnlyList<DamagedTileState> damagedTilesStatus)
    {
        Circuit clonedCircuit = circuit.Clone();

        FindFittedTile(clonedCircuit, 0, damagedTilesStatus);
        
        Console.WriteLine(clonedCircuit.ToString());
        
        return clonedCircuit;
    }

    private static bool FindFittedTile(
        Circuit circuit,
        int currentDamagedTileStatusIndex,
        IReadOnlyList<DamagedTileState> damagedTilesStatus)
    {
        if (currentDamagedTileStatusIndex >= damagedTilesStatus.Count)
        {
            return true;
        }

        DamagedTileState currentTileStatus = damagedTilesStatus[currentDamagedTileStatusIndex];

        bool fit = false;
        
        for (int candidateIndex = 0; candidateIndex < currentTileStatus.Candidates.Count && !fit; candidateIndex++)
        {
            ITile currentTile = currentTileStatus.Candidates[candidateIndex];
            
            Console.WriteLine($"[{currentTileStatus.Location}] [{candidateIndex+1}/{currentTileStatus.Candidates.Count}] Testing tile {currentTile} at location.");
            
            var tileConnects = TileDeducer.TestTile(
                circuit,
                currentTileStatus.Location.Row,
                currentTileStatus.Location.Column,
                currentTile);

            if (!tileConnects)
            {
                Console.WriteLine($"  [{currentTileStatus.Location}] [{candidateIndex+1}/{currentTileStatus.Candidates.Count}] Tile {currentTile} does not fit at location.");
                
                //  The current tile doesn't fit. Get the next one.
                continue;
            }
            
            Console.WriteLine($"  [{currentTileStatus.Location}] [{candidateIndex+1}/{currentTileStatus.Candidates.Count}] Tile {currentTile} fits at location.");

            
            //  The current tile fits. Place it in the circuit.
            circuit[currentTileStatus.Location.Row, currentTileStatus.Location.Column] = currentTile;

            Console.WriteLine(circuit);
            
            if (!circuit.IsClosedLoopValid())
            {
                Console.WriteLine($"  [{currentTileStatus.Location}] [{candidateIndex+1}/{currentTileStatus.Candidates.Count}] Tile {currentTile} creates in the closed loop.");

                Console.WriteLine(circuit);
                
                //  The current tile doesn't fit. Get the next one.
                continue;
            }
            
            Console.WriteLine($"  [{currentTileStatus.Location}] [{candidateIndex+1}/{currentTileStatus.Candidates.Count}] Tile {currentTile} does not create a closed loop.");

            fit = FindFittedTile(
                circuit,
                currentDamagedTileStatusIndex + 1,
                damagedTilesStatus);
        }

        if (!fit)
        {
            //  No tile fits. Reset the current tile to damaged.
            circuit[currentTileStatus.Location.Row, currentTileStatus.Location.Column] =
                new DamagedTile(currentTileStatus.Candidates);
        }

        return fit;
    }
    
    private static Circuit InitializeCandidateTiles(Circuit circuit)
    {
        List<List<ITile>> candidateTiles = [];

        for (uint row = 0; row < circuit.Height; row++)
        {
            var rowTiles = new List<ITile>();
            
            for (uint column = 0; column < circuit.Width; column++)
            {
                if (circuit[row, column].IsNot(Tiles.Damaged))
                {
                    rowTiles.Add(circuit[row, column]);
                    continue;
                }
                
                rowTiles.Add(new DamagedTile([
                    Tiles.Vertical, Tiles.Horizontal, Tiles.BelowRight, Tiles.BelowLeft, Tiles.AboveRight,
                    Tiles.AboveLeft
                ]));

            }
            
            candidateTiles.Add(rowTiles);
        }

        return new Circuit(candidateTiles);
    }
}