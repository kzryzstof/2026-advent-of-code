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

    
    
    public static void CloseLoop(Circuit circuit)
    {
        var candidateCircuit = InitializeCandidateTiles(circuit);

        bool loopClosed;
        
        do
        {
            loopClosed = false;

            // var bestCandidates = candidateCircuit
            //     .SelectMany(rowTiles => rowTiles)
            //     .OfType<CandidateTile>()
            //     .GroupBy(candidateTile => string.Concat(candidateTile.Values.Order()))
            //     .ToList();
            
            for (uint row = 0; row < circuit.Height; row++)
            {
                for (uint column = 0; column < circuit.Width; column++)
                {
                    if (candidateCircuit[row,column] is KnownTile)
                    {
                        continue;
                    }
                    
                    var candidateTile = (CandidateTile)candidateCircuit[row,column];

                    List<ITile> latestCandidateValues = [];
                    
                    foreach (var tile in candidateTile.Values)
                    {
                        bool canConnect = TileDeducer.TestDeduceTile(candidateCircuit, row, column, tile);

                        if (canConnect)
                        {
                            latestCandidateValues.Add(tile);    
                        }
                    }

                    if (latestCandidateValues.Count != 0)
                    {
                        if (latestCandidateValues.Count == 1)
                        {
                            candidateCircuit[row, column] = latestCandidateValues[0];
                        }
                        else
                        {
                            candidateCircuit[row, column] = new CandidateTile(latestCandidateValues);
                        }
                    }
                }
            }
            
        } while (!loopClosed);
    }

    private static Circuit InitializeCandidateTiles(Circuit circuit)
    {
        List<List<ITile>> candidateTiles = [];

        for (uint row = 0; row < circuit.Height; row++)
        {
            var rowTiles = new List<ITile>();
            
            for (uint column = 0; column < circuit.Width; column++)
            {
                if (circuit[row, column] != Tiles.Damaged)
                {
                    rowTiles.Add(circuit[row, column]);
                    continue;
                }
                
                rowTiles.Add(new CandidateTile([
                    Tiles.Vertical, Tiles.Horizontal, Tiles.BelowRight, Tiles.BelowLeft, Tiles.AboveRight,
                    Tiles.AboveLeft
                ]));

            }
            
            candidateTiles.Add(rowTiles);
        }

        return new Circuit(candidateTiles);
    }
}