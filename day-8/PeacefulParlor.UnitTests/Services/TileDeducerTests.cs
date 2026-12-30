using AwesomeAssertions;
using Octelys.AdventOfCode.PeacefulParlor.Entities;
using Octelys.AdventOfCode.PeacefulParlor.Services;
using Octelys.AdventOfCode.PeacefulParlor.UnitTests.Infrastructure.Extensions;

namespace Octelys.AdventOfCode.PeacefulParlor.UnitTests.Services;

public class TileDeducerTests
{
    [Fact]
    public void TryDeduceTile_UpperLeftTileIsDamaged_BelowRightReturned()
    {
        //  Arrange.
        var tiles = new List<List<KnownTile>>
        {
            new () { '.', '.', '.' },
            new () { '.', '.', '.' },
            new () { '.', '.', '.' }
        }.ToTiles();

        var circuit = new Circuit(tiles);

        //  Act.
        (bool _, ITile tile) = TileDeducer.TryDeduceTile(circuit, 0, 0);

        //  Assert.
        tile.Should().Be(Tiles.BelowRight);
    }
    
    [Fact]
    public void TryDeduceTile_UpperRightTileIsDamaged_BelowLeftReturned()
    {
        //  Arrange.
        var tiles = new List<List<KnownTile>>
        {
            new () { '.', '.', '.' },
            new () { '.', '.', '.' },
            new () { '.', '.', '.' }
        }.ToTiles();

        var circuit = new Circuit(tiles);

        //  Act.
        (bool _, ITile tile) = TileDeducer.TryDeduceTile(circuit, 0, 2);

        //  Assert.
        tile.Should().Be(Tiles.BelowLeft);
    }
    
    [Fact]
    public void TryDeduceTile_LowerRightTileIsDamaged_AboveLeftReturned()
    {
        //  Arrange.
        var tiles = new List<List<KnownTile>>
        {
            new () { '.', '.', '.' },
            new () { '.', '.', '.' },
            new () { '.', '.', '.' }
        }.ToTiles();

        var circuit = new Circuit(tiles);

        //  Act.
        (bool _, ITile tile) = TileDeducer.TryDeduceTile(circuit, 2, 2);

        //  Assert.
        tile.Should().Be(Tiles.AboveLeft);
    }
    
    [Fact]
    public void TryDeduceTile_LowerLeftTileIsDamaged_AboveRightReturned()
    {
        //  Arrange.
        var tiles = new List<List<KnownTile>>
        {
            new () { '.', '.', '.' },
            new () { '.', '.', '.' },
            new () { '.', '.', '.' }
        }.ToTiles();

        var circuit = new Circuit(tiles);

        //  Act.
        (bool _, ITile tile) = TileDeducer.TryDeduceTile(circuit, 2, 0);

        //  Assert.
        tile.Should().Be(Tiles.AboveRight);
    }
}