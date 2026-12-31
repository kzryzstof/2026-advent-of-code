using AwesomeAssertions;
using Octelys.AdventOfCode.PeacefulParlor.Entities;
using Octelys.AdventOfCode.PeacefulParlor.Services;
using Octelys.AdventOfCode.PeacefulParlor.UnitTests.Infrastructure.Extensions;

namespace Octelys.AdventOfCode.PeacefulParlor.UnitTests.Services;

public class CircuitRepairerTests
{
    [Fact]
    public void RepairDamagedTiles_CircuitIsSmall_CircuitRepaired()
    {
        //  Arrange.
        var tiles = new List<List<KnownTile>>
        {
            new () { '.', '.', '.' },
            new () { '.', '#', '.' },
            new () { '.', '.', '.' }
        }.ToTiles();

        var circuit = new Circuit(tiles);

        //  Act.
        CircuitRepairer.Repair(circuit);

        //  Assert.
        circuit.Tiles.Count.Should().Be(3);
        circuit.Tiles[0].Should().BeEquivalentTo(new List<KnownTile> { 'F', '-', '7' });
        circuit.Tiles[1].Should().BeEquivalentTo(new List<KnownTile> { '|', '#', '|' });
        circuit.Tiles[2].Should().BeEquivalentTo(new List<KnownTile> { 'L', '-', 'J' });
    }
    
    [Fact]
    public void RepairDamagedTiles_CircuitIsExample_CircuitRepaired()
    {
        //  Arrange.
        var tiles = new List<List<KnownTile>>
        {
            new () { '.', '.', '.', '#', '.', '.' },
            new () { '.', '.', '.', '.', '.', '.' },
            new () { 'F', '.', '.', '.', 'F', '.' },
            new () { 'L', '.', '.', '7', '.', '.' },
            new () { '.', '.', '.', '.', '.', '.' },
            new () { '.', '.', '.', '#', '.', '.' }
        }.ToTiles();

        var circuit = new Circuit(tiles);

        //  Act.
        CircuitRepairer.Repair(circuit);

        //  Assert.
        circuit.Tiles.Count.Should().Be(6);
        circuit.Tiles[0].Should().BeEquivalentTo(new List<KnownTile> { 'F', '-', '7', '#', 'F', '7' });
        circuit.Tiles[1].Should().BeEquivalentTo(new List<KnownTile> { 'L', '.', '.', '.', '.', '.' });
        circuit.Tiles[2].Should().BeEquivalentTo(new List<KnownTile> { 'F', '.', '.', 'J', 'F', '.' });
        circuit.Tiles[3].Should().BeEquivalentTo(new List<KnownTile> { 'L', '.', '.', '7', '.', '.' });
        circuit.Tiles[4].Should().BeEquivalentTo(new List<KnownTile> { 'F', '.', '.', '.', '.', '.' });
        circuit.Tiles[5].Should().BeEquivalentTo(new List<KnownTile> { 'L', '-', 'J', '#', 'L', 'J' });
    }

    [Fact]
    public void RepairDamagedTiles_CircuitIsLarge_CircuitRepaired()
    {
        //  Arrange.
        var tiles = new List<List<KnownTile>>
        {
            new () { '.', '.', '.', '.', '.', '.', '.', '.', '.', '.' },
            new () { '.', '|', '.', 'F', '.', '.', '|', '.', '.', '.' },
            new () { '.', '.', '|', '.', '.', '.', '.', '-', '.', '.' },
            new () { '.', '.', '.', 'L', '.', 'F', '-', '.', '.', 'J' },
            new () { 'L', '.', '.', '.', '#', '.', '.', '.', '-', '.' },
            new () { '.', '.', '.', '.', '.', '-', '.', '.', '.', '|' },
            new () { '.', '.', '7', '#', 'L', '.', '.', '|', '.', '.' },
            new () { '|', '.', '.', '.', '.', '.', '.', '.', '.', '.' },
            new () { '.', '.', '|', '|', '.', '.', '-', '.', '-', '.' },
            new () { '.', '.', '.', '.', '.', '.', '.', '.', '.', '.' }
        }.ToTiles();

        var circuit = new Circuit(tiles);

        //  Act.
        CircuitRepairer.Repair(circuit);

        //  Assert.
        circuit.Tiles.Count.Should().Be(10);
        circuit.Tiles[0].Should().BeEquivalentTo(new List<KnownTile> { 'F', '7', 'F', '-', '.', '.', '.', '.', '.', '7' });
        circuit.Tiles[1].Should().BeEquivalentTo(new List<KnownTile> { '|', '|', '|', 'F', '.', '.', '|', 'L', '.', '.' });
        circuit.Tiles[2].Should().BeEquivalentTo(new List<KnownTile> { '.', '.', '|', '|', 'F', 'J', 'L', '-', '.', '.' });
        circuit.Tiles[3].Should().BeEquivalentTo(new List<KnownTile> { '.', '.', '.', 'L', 'J', 'F', '-', '.', '.', 'J' });
        circuit.Tiles[4].Should().BeEquivalentTo(new List<KnownTile> { 'L', '.', '.', '7', '#', 'L', '.', '.', '-', '7' });
        circuit.Tiles[5].Should().BeEquivalentTo(new List<KnownTile> { 'F', '.', '.', 'J', 'F', '-', '.', 'F', '7', '|' });
        circuit.Tiles[6].Should().BeEquivalentTo(new List<KnownTile> { '|', 'F', '7', '#', 'L', '.', '.', '|', '|', '|' });
        circuit.Tiles[7].Should().BeEquivalentTo(new List<KnownTile> { '|', '|', '|', 'F', '.', '.', '.', 'J', 'L', 'J' });
        circuit.Tiles[8].Should().BeEquivalentTo(new List<KnownTile> { '|', '|', '|', '|', '.', '.', '-', '-', '-', '7' });
        circuit.Tiles[9].Should().BeEquivalentTo(new List<KnownTile> { 'L', 'J', 'L', 'J', 'L', '-', '-', '-', '-', 'J' });
    }
    
    [Fact]
    public void CloseLoop_CircuitIsExample_CircuitClosed()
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
        CircuitRepairer.Repair(circuit);
        
        //  Act.
        Circuit repairedCircuit = CircuitRepairer.CloseLoop(circuit);

        //  Assert.
        repairedCircuit.Tiles.Count.Should().Be(6);
        repairedCircuit.Tiles[0].Should().BeEquivalentTo(new List<KnownTile> { 'F', '-', '7', '#', 'F', '7' });
        repairedCircuit.Tiles[1].Should().BeEquivalentTo(new List<KnownTile> { 'L', '7', '|', 'F', 'J', '|' });
        repairedCircuit.Tiles[2].Should().BeEquivalentTo(new List<KnownTile> { 'F', 'J', 'L', 'J', 'F', 'J' });
        repairedCircuit.Tiles[3].Should().BeEquivalentTo(new List<KnownTile> { 'L', '7', 'F', '7', 'L', '7' });
        repairedCircuit.Tiles[4].Should().BeEquivalentTo(new List<KnownTile> { 'F', 'J', '|', 'L', '7', '|' });
        repairedCircuit.Tiles[5].Should().BeEquivalentTo(new List<KnownTile> { 'L', '-', 'J', '#', 'L', 'J' });
    }
    
    [Fact]
    public void CloseLoop_CircuitIsLarge_CircuitClosed()
    {
        //  Arrange.
        var tiles = new List<List<KnownTile>>
        {
            new () { 'F', '7', 'F', '-', '.', '.', '.', '.', '.', '7' },
            new () { '|', '|', '|', 'F', '.', '.', '|', 'L', '.', '.' },
            new () { '.', '.', '|', '|', 'F', 'J', 'L', '-', '.', '.' },
            new () { '.', '.', '.', 'L', 'J', 'F', '-', '.', '.', 'J' },
            new () { 'L', '.', '.', '7', '#', 'L', '.', '.', '-', '7' },
            new () { 'F', '.', '.', 'J', 'F', '-', '.', 'F', '7', '|' },
            new () { '|', 'F', '7', '#', 'L', '.', '.', '|', '|', '|' },
            new () { '|', '|', '|', 'F', '.', '.', '.', 'J', 'L', 'J' },
            new () { '|', '|', '|', '|', '.', '.', '-', '-', '-', '7' },
            new () { 'L', 'J', 'L', 'J', 'L', '-', '-', '-', '-', 'J' }
        }.ToTiles();

        var circuit = new Circuit(tiles);
        CircuitRepairer.Repair(circuit);
        
        //  Act.
        Circuit repairedCircuit = CircuitRepairer.CloseLoop(circuit);

        //  Assert.
        repairedCircuit.Tiles.Count.Should().Be(10);
        repairedCircuit.Tiles[0].Should().BeEquivalentTo(new List<KnownTile> { 'F', '7', 'F', '-', '7', 'F', '7', 'F', '-', '7' });
        repairedCircuit.Tiles[1].Should().BeEquivalentTo(new List<KnownTile> { '|', '|', '|', 'F', 'J', '|', '|', 'L', '7', '|' });
        repairedCircuit.Tiles[2].Should().BeEquivalentTo(new List<KnownTile> { '|', '|', '|', '|', 'F', 'J', 'L', '-', 'J', '|' });
        repairedCircuit.Tiles[3].Should().BeEquivalentTo(new List<KnownTile> { '|', 'L', 'J', 'L', 'J', 'F', '-', '-', '-', 'J' });
        repairedCircuit.Tiles[4].Should().BeEquivalentTo(new List<KnownTile> { 'L', '-', '-', '7', '#', 'L', '-', '-', '-', '7' });
        repairedCircuit.Tiles[5].Should().BeEquivalentTo(new List<KnownTile> { 'F', '-', '-', 'J', 'F', '-', '7', 'F', '7', '|' });
        repairedCircuit.Tiles[6].Should().BeEquivalentTo(new List<KnownTile> { '|', 'F', '7', '#', 'L', '7', '|', '|', '|', '|' });
        repairedCircuit.Tiles[7].Should().BeEquivalentTo(new List<KnownTile> { '|', '|', '|', 'F', '7', '|', 'L', 'J', 'L', 'J' });
        repairedCircuit.Tiles[8].Should().BeEquivalentTo(new List<KnownTile> { '|', '|', '|', '|', '|', 'L', '-', '-', '-', '7' });
        repairedCircuit.Tiles[9].Should().BeEquivalentTo(new List<KnownTile> { 'L', 'J', 'L', 'J', 'L', '-', '-', '-', '-', 'J' });
    }
}
