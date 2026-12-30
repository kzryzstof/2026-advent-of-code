using AwesomeAssertions;
using Octelys.AdventOfCode.PeacefulParlor.Entities;
using Octelys.AdventOfCode.PeacefulParlor.Services;

namespace Octelys.AdventOfCode.PeacefulParlor.UnitTests.Services;

public class TilerTests
{
    [Fact]
    public void FindTile_UpperLeftTileIsDamaged_BelowRightReturned()
    {
        //  Arrange.
        var tiles = new List<List<char>>
        {
            new () { '.', '.', '.' },
            new () { '.', '.', '.' },
            new () { '.', '.', '.' }
        };

        var circuit = new Circuit(tiles);

        //  Act.
        char tile = Tiler.FindTile(circuit, 0, 0);

        //  Assert.
        tile.Should().Be(Tiles.BelowRight);
    }
    
    [Fact]
    public void FindTile_UpperRightTileIsDamaged_BelowLeftReturned()
    {
        //  Arrange.
        var tiles = new List<List<char>>
        {
            new () { '.', '.', '.' },
            new () { '.', '.', '.' },
            new () { '.', '.', '.' }
        };

        var circuit = new Circuit(tiles);

        //  Act.
        char tile = Tiler.FindTile(circuit, 0, 2);

        //  Assert.
        tile.Should().Be(Tiles.BelowLeft);
    }
    
    [Fact]
    public void FindTile_LowerRightTileIsDamaged_AboveLeftReturned()
    {
        //  Arrange.
        var tiles = new List<List<char>>
        {
            new () { '.', '.', '.' },
            new () { '.', '.', '.' },
            new () { '.', '.', '.' }
        };

        var circuit = new Circuit(tiles);

        //  Act.
        char tile = Tiler.FindTile(circuit, 2, 2);

        //  Assert.
        tile.Should().Be(Tiles.AboveLeft);
    }
    
    [Fact]
    public void FindTile_LowerLeftTileIsDamaged_AboveRightReturned()
    {
        //  Arrange.
        var tiles = new List<List<char>>
        {
            new () { '.', '.', '.' },
            new () { '.', '.', '.' },
            new () { '.', '.', '.' }
        };

        var circuit = new Circuit(tiles);

        //  Act.
        char tile = Tiler.FindTile(circuit, 2, 0);

        //  Assert.
        tile.Should().Be(Tiles.AboveRight);
    }
}