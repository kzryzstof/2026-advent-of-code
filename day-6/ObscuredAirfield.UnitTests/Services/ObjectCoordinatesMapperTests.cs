using System.Text;
using Octelys.AdventOfCode.ObscuredAirfield.IO;
using Octelys.AdventOfCode.ObscuredAirfield.Services;

namespace Octelys.AdventOfCode.ObscuredAirfield.UnitTests.Services;

public class ObjectCoordinatesMapperTests
{
    [Fact]
    public async Task Map_()
    {
        // Arrange
        const string Line = "7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3";

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(Line));

        var lights = await LightsReader.ReadAsync(stream);
        
        DepthAssigner.Assign(lights.Values);

        // Act
        ObjectCoordinatesMapper.Map(lights.Values);

        // Assert
        
        /*
        var squareCircumference = lights.Values.Count(l => l.Depth == 1);
        var pointsPerSide = (int)Math.Floor((squareCircumference + 4d) / 4d);
        
        var light1 = lights.Single(l => l.Value.Id == "1");
        light1.Value.WorldCoordinates = new Coordinates(11, 20);
        
        var light2 = lights.Single(l => l.Value.Id == "2");
        light2.Value.WorldCoordinates = new Coordinates(10, 22);
        
        var vector21 = new Vector(light2.Value.WorldCoordinates.Value.X - light1.Value.WorldCoordinates.Value.X, light2.Value.WorldCoordinates.Value.Y - light1.Value.WorldCoordinates.Value.Y);
        
        var light3 = lights.Single(l => l.Value.Id == "3");
        light3.Value.WorldCoordinates = new Coordinates(12, 20);
        */
        
        
    }
}