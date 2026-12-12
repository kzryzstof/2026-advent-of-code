using System.Text;
using AwesomeAssertions;
using Octelys.AdventOfCode.LavaFlows.Entities;
using Octelys.AdventOfCode.LavaFlows.IO;

namespace Octelys.AdventOfCode.LavaFlows.UnitTests.IO;

public class InstructionsReaderTests
{
    [Fact]
    public async Task ReadAsync_EightLocationsReturned()
    {
        //  Arrange.
        const string Line = "A is at 10606,13707\nB is +17,-161 from A\nC is -91,+60 from D\nE is at 10379,13888\nG is +0,-0 from H\nSHOVEL is between F and C\nF is at 9960,13817\nD is between E and B";

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(Line));

        //  Act.
        Instructions instructions = await InstructionsReader.ReadAsync(stream);
        
        //  Assert.
        instructions.Locations.Count.Should().Be(8);
        
        instructions.Locations.Should().Contain(l => l.Value.Id == "A");
        instructions.Locations.First(l => l.Value.Id == "A").Value.Coordinates.Should().BeOfType<KnownCoordinates>();
        instructions.Locations.First(l => l.Value.Id == "A").Value.Coordinates.Should().Be(new KnownCoordinates(10606, 13707));
        
        instructions.Locations.Should().Contain(l => l.Value.Id == "B");
        instructions.Locations.First(l => l.Value.Id == "B").Value.Coordinates.Should().BeOfType<OffsetFromCoordinates>();
        instructions.Locations.First(l => l.Value.Id == "B").Value.Coordinates.Should().Be(new OffsetFromCoordinates("A", new Offset(17, -161)));
        
        instructions.Locations.Should().Contain(l => l.Value.Id == "C");
        instructions.Locations.First(l => l.Value.Id == "C").Value.Coordinates.Should().BeOfType<OffsetFromCoordinates>();
        instructions.Locations.First(l => l.Value.Id == "C").Value.Coordinates.Should().Be(new OffsetFromCoordinates("D", new Offset(-91, 60)));
        
        instructions.Locations.Should().Contain(l => l.Value.Id == "D");
        instructions.Locations.First(l => l.Value.Id == "D").Value.Coordinates.Should().BeOfType<BetweenCoordinates>();
        instructions.Locations.First(l => l.Value.Id == "D").Value.Coordinates.Should().Be(new BetweenCoordinates("E", "B"));
        
        instructions.Locations.Should().Contain(l => l.Value.Id == "E");
        instructions.Locations.First(l => l.Value.Id == "E").Value.Coordinates.Should().BeOfType<KnownCoordinates>();
        instructions.Locations.First(l => l.Value.Id == "E").Value.Coordinates.Should().Be(new KnownCoordinates(10379, 13888));

        instructions.Locations.Should().Contain(l => l.Value.Id == "F");
        instructions.Locations.First(l => l.Value.Id == "F").Value.Coordinates.Should().BeOfType<KnownCoordinates>();
        instructions.Locations.First(l => l.Value.Id == "F").Value.Coordinates.Should().Be(new KnownCoordinates(9960, 13817));
        
        instructions.Locations.Should().Contain(l => l.Value.Id == "G");
        instructions.Locations.First(l => l.Value.Id == "G").Value.Coordinates.Should().BeOfType<OffsetFromCoordinates>();
        
        instructions.Locations.Should().Contain(l => l.Value.Id == "SHOVEL");
        instructions.Locations.First(l => l.Value.Id == "SHOVEL").Value.Coordinates.Should().BeOfType<BetweenCoordinates>();
        instructions.Locations.First(l => l.Value.Id == "SHOVEL").Value.Coordinates.Should().Be(new BetweenCoordinates("F", "C"));
    }

}