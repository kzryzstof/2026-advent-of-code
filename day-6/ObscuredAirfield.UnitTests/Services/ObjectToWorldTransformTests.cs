using System.Text;
using AwesomeAssertions;
using Octelys.AdventOfCode.ObscuredAirfield.Entities;
using Octelys.AdventOfCode.ObscuredAirfield.IO;
using Octelys.AdventOfCode.ObscuredAirfield.Services;

namespace Octelys.AdventOfCode.ObscuredAirfield.UnitTests.Services;

public sealed class ObjectToWorldTransformTests
{
    [Fact]
    public async Task SetWorldCoordinates_LightWorldCoordinatesSet()
    {
        // Arrange
        const string Line = "7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3";

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(Line));

        var lights = await LightsReader.ReadAsync(stream);
        
        DepthAssigner.Assign(lights.Values);

        ObjectCoordinatesMapper.Map(lights.Values);

        // Act
        var light1 = lights.Single(l => l.Value.Id == "1");
        light1.Value.WorldCoordinates = new Coordinates(11, 20);
        
        var light2 = lights.Single(l => l.Value.Id == "2");
        light2.Value.WorldCoordinates = new Coordinates(10, 22);
        
        var light3 = lights.Single(l => l.Value.Id == "3");
        light3.Value.WorldCoordinates = new Coordinates(12, 20);
        
        var affineTransform = ObjectToWorldTransform.Transform(lights.Values, [light1.Value, light2.Value, light3.Value]);
        
        var light7 = lights.Single(l => l.Value.Id == "7").Value;
        affineTransform.SetWorldCoordinates(light7);
        
        // Assert
        light7.WorldCoordinates.Should().Be(new Coordinates(12, 22));
    }
}