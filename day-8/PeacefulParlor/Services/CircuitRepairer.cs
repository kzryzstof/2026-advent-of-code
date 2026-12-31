using Octelys.AdventOfCode.PeacefulParlor.Entities;

namespace Octelys.AdventOfCode.PeacefulParlor.Services;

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

    
    
    public static void CloseLoop(Circuit initialCircuit)
    {
        Circuit circuit = InitializeCandidateTiles(initialCircuit);

        bool loopClosed;
        
        do
        {
            loopClosed = false;

            var bestCandidates = circuit
                .Tiles
                .SelectMany(rowTiles => rowTiles)
                .OfType<DamagedTile>()
                .GroupBy(damageTile => string.Concat(damageTile.Values.Count))
                .ToList();
            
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
                        }
                        else
                        {
                            circuit[row, column] = new DamagedTile(latestCandidateValues);
                        }
                    }
                }
            }
            
        } while (circuit.Tiles.All(t => t is KnownTile));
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