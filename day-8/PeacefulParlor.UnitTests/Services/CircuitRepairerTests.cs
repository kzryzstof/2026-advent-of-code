using AwesomeAssertions;
using Octelys.AdventOfCode.PeacefulParlor.Entities;
using Octelys.AdventOfCode.PeacefulParlor.Services;

namespace Octelys.AdventOfCode.PeacefulParlor.UnitTests.Services;

public class CircuitRepairerTests
{
    [Fact]
    public void RepairDamagedTiles_CircuitIsSmall_CircuitRepaired()
    {
        //  Arrange.
        var tiles = new List<List<char>>
        {
            new () { '.', '.', '.' },
            new () { '.', '#', '.' },
            new () { '.', '.', '.' }
        };

        var circuit = new Circuit(tiles);

        //  Act.
        CircuitRepairer.Repair(circuit);

        //  Assert.
        circuit.Tiles.Count.Should().Be(3);
        circuit.Tiles[0].Should().BeEquivalentTo(new List<char> { 'F', '-', '7' });
        circuit.Tiles[1].Should().BeEquivalentTo(new List<char> { '|', '#', '|' });
        circuit.Tiles[2].Should().BeEquivalentTo(new List<char> { 'L', '-', 'J' });
    }
    
    [Fact]
    public void RepairDamagedTiles_CircuitIsExample_CircuitRepaired()
    {
        //  Arrange.
        var tiles = new List<List<char>>
        {
            new () { '.', '.', '.', '#', '.', '.' },
            new () { '.', '.', '.', '.', '.', '.' },
            new () { 'F', '.', '.', '.', 'F', '.' },
            new () { 'L', '.', '.', '7', '.', '.' },
            new () { '.', '.', '.', '.', '.', '.' },
            new () { '.', '.', '.', '#', '.', '.' }
        };

        var circuit = new Circuit(tiles);

        //  Act.
        CircuitRepairer.Repair(circuit);

        //  Assert.
        circuit.Tiles.Count.Should().Be(6);
        circuit.Tiles[0].Should().BeEquivalentTo(new List<char> { 'F', '-', '7', '#', 'F', '7' });
        circuit.Tiles[1].Should().BeEquivalentTo(new List<char> { 'L', '.', '.', '.', '.', '.' });
        circuit.Tiles[2].Should().BeEquivalentTo(new List<char> { 'F', '.', '.', 'J', 'F', '.' });
        circuit.Tiles[3].Should().BeEquivalentTo(new List<char> { 'L', '.', '.', '7', '.', '.' });
        circuit.Tiles[4].Should().BeEquivalentTo(new List<char> { 'F', '.', '.', '.', '.', '.' });
        circuit.Tiles[5].Should().BeEquivalentTo(new List<char> { 'L', '-', 'J', '#', 'L', 'J' });
    }
}