using System.Text;
using AwesomeAssertions;
using Octelys.AdventOfCode.ObscuredAirfield.Entities;
using Octelys.AdventOfCode.ObscuredAirfield.IO;
using Octelys.AdventOfCode.ObscuredAirfield.Services;

namespace Octelys.AdventOfCode.ObscuredAirfield.UnitTests.Services;

public class ObjectCoordinatesMapperTests
{
    [Fact]
    public async Task Map_CenterLightIsAt11()
    {
        // Arrange
        const string Line = "7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3";

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(Line));

        var lights = await LightsReader.ReadAsync(stream);
        
        DepthAssigner.Assign(lights.Values);

        // Act
        ObjectCoordinatesMapper.Map(lights.Values);

        // Assert
        lights
            .First(l => l.Value.Id == "6")
            .Value
            .ObjectCoordinates
            .Should()
            .Be(new Coordinates(1, 1));
    }
}