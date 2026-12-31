using AwesomeAssertions;
using Octelys.AdventOfCode.PeacefulParlor.Entities;
using Octelys.AdventOfCode.PeacefulParlor.Services;
using Octelys.AdventOfCode.PeacefulParlor.UnitTests.Infrastructure.Extensions;

namespace Octelys.AdventOfCode.PeacefulParlor.UnitTests.Services;

public class PrinterTests
{
    [Fact]
    public void Print_CircuitIsSmall_DurationReturned()
    {
        //  Arrange.
        var tiles = new List<List<KnownTile>>
        {
            new () { 'F', '-', '7' },
            new () { '|', '#', '|' },
            new () { 'L', '-', 'J' }
        }.ToTiles();

        var circuit = new Circuit(tiles);

        //  Act.
        var duration = Printer.Print(circuit);

        //  Assert.
        duration.Should().Be(50_104);
    }
    
    [Fact]
    public void Print_CircuitIsDefault_DurationReturned()
    {
        //  Arrange.
        var tiles = new List<List<KnownTile>>
        {
            new () { 'F', '-', '7', '#', 'F', '7' },
            new () { 'L', '.', '.', '.', '.', '.' },
            new () { 'F', '.', '.', 'J', 'F', '.' },
            new () { 'L', '.', '.', '7', '.', '.' },
            new () { 'F', '.', '.', '.', '.', '.' },
            new () { 'L', '-', 'J', '#', 'L', 'J' }
        }.ToTiles();

        var circuit = new Circuit(tiles);

        //  Act.
        var duration = Printer.Print(circuit);

        //  Assert.
        duration.Should().Be(290_521);
    }
    
    
    [Fact]
    public void Print_CircuitIsLarge_DurationReturned()
    {
        //  Arrange.
        var tiles = new List<List<KnownTile>>
        {
            new() { 'F', '7', 'F', '-', '.', '.', '.', '.', '.', '7' },
            new() { '|', '|', '|', 'F', '.', '.', '|', 'L', '.', '.' },
            new() { '.', '.', '|', '|', 'F', 'J', 'L', '-', '.', '.' },
            new() { '.', '.', '.', 'L', 'J', 'F', '-', '.', '.', 'J' },
            new() { 'L', '.', '.', '7', '#', 'L', '.', '.', '-', '7' },
            new() { 'F', '.', '.', 'J', 'F', '-', '.', 'F', '7', '|' },
            new() { '|', 'F', '7', '#', 'L', '.', '.', '|', '|', '|' },
            new() { '|', '|', '|', 'F', '.', '.', '.', 'J', 'L', 'J' },
            new() { '|', '|', '|', '|', '.', '.', '-', '-', '-', '7' },
            new() { 'L', 'J', 'L', 'J', 'L', '-', '-', '-', '-', 'J' }
        }.ToTiles();

        var circuit = new Circuit(tiles);

        //  Act.
        var duration = Printer.Print(circuit);

        //  Assert.
        duration.Should().Be(1_853_455);
    }
}