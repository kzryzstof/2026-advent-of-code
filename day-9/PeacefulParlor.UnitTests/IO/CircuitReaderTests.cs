using System.Text;
using AwesomeAssertions;
using Octelys.AdventOfCode.PeacefulParlor.Entities;
using Octelys.AdventOfCode.PeacefulParlor.IO;
using Octelys.AdventOfCode.PeacefulParlor.Services;

namespace Octelys.AdventOfCode.PeacefulParlor.UnitTests.IO;

public class CircuitReaderTests
{
    [Fact]
    public async Task ReadAsync_DefaultCircuit_CircuitReturned()
    { 
        //  Arrange.
        const string DefaultCircuit = "...#..\n......\nF...F.\nL..7..\n......\n...#..";

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(DefaultCircuit));
        
        //  Act.
        Circuit circuit = await CircuitReader.ReadAsync(stream);

        //  Assert.
        circuit.Tiles.Count.Should().Be(6);
        circuit.Tiles[0].Should().BeEquivalentTo(new List<KnownTile> { '.', '.', '.', '#', '.', '.' });
        circuit.Tiles[1].Should().BeEquivalentTo(new List<KnownTile> { '.', '.', '.', '.', '.', '.' });
        circuit.Tiles[2].Should().BeEquivalentTo(new List<KnownTile> { 'F', '.', '.', '.', 'F', '.' });
        circuit.Tiles[3].Should().BeEquivalentTo(new List<KnownTile> { 'L', '.', '.', '7', '.', '.' });
        circuit.Tiles[4].Should().BeEquivalentTo(new List<KnownTile> { '.', '.', '.', '.', '.', '.' });
        circuit.Tiles[5].Should().BeEquivalentTo(new List<KnownTile> { '.', '.', '.', '#', '.', '.' });
    }
}