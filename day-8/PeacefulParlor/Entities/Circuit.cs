namespace Octelys.AdventOfCode.PeacefulParlor.Entities;

public sealed class Circuit
{
    public List<List<char>> Tiles { get; }
    
    public Circuit(List<List<char>> tiles)
    {
        Tiles = tiles;
    }
}