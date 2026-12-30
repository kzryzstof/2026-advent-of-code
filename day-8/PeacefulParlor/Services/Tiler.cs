using Octelys.AdventOfCode.PeacefulParlor.Entities;

namespace Octelys.AdventOfCode.PeacefulParlor.Services;

public static class Tiler
{
    public static char FindTile(
        Circuit circuit, 
        uint row,
        uint column)
    {
        var currentTile = circuit[row, column];

        if (currentTile != Tiles.Damaged)
        {
            return currentTile;
        }

        if (row == 0 && column == 0)
        {
            return Tiles.BelowRight;
        }
        
        if (row == 0 && column == circuit.Width - 1)
        {
            return Tiles.BelowLeft;
        }
        
        if (row == circuit.Height - 1 && column == 0)
        {
            return Tiles.AboveRight;
        }
        
        if (row == circuit.Height - 1 && column == circuit.Width - 1)
        {
            return Tiles.AboveLeft;
        }
        
        return Tiles.None;
    } 
}