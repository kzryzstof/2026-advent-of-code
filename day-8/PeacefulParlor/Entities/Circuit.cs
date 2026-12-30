namespace Octelys.AdventOfCode.PeacefulParlor.Entities;

public sealed class Circuit
{
    public List<List<char>> Tiles { get; }
    
    public uint Height => (uint)Tiles.Count;
    
    public uint Width => (uint)Tiles[0].Count;
    
    public char this[uint row, uint column]
    {
        get => Tiles[(int)row][(int)column];
        set => Tiles[(int)row][(int)column] = value;
    }
    
    public Circuit(List<List<char>> tiles)
    {
        Tiles = tiles;
    }
}