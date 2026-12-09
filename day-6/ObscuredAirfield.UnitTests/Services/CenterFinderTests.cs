using System.Text;
using AwesomeAssertions;
using Octelys.AdventOfCode.ObscuredAirfield.Entities;
using Octelys.AdventOfCode.ObscuredAirfield.IO;
using Octelys.AdventOfCode.ObscuredAirfield.Services;

namespace Octelys.AdventOfCode.ObscuredAirfield.UnitTests.Services;

public class CenterFinderTests
{
    [Fact]
    public async Task FindCenter_LightningSystemHas9Lights_CenterReturned()
    {
        // Arrange
        const string Line = "7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3";

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(Line));

        var lights = await LightsReader.ReadAsync(stream);

        // Act
        Light centerLight = CenterFinder.FindCenter(lights.Values);

        // Assert
        centerLight.Id.Should().Be("6");
    }
    
    [Fact]
    public async Task FindCenter_LightningSystemHas25Lights_CenterReturned()
    {
        //  Arrange.
        //  A--D--G--J--M
        //  |  |  |  |  |
        //  B--E--H--K--N
        //  |  |  |  |  |
        //  C--F--I--L--O
        //  |  |  |  |  |
        //  S--T--U--V--W
        //  |  |  |  |  |
        //  Y--Z--0--1--2
        const string Line = "L-O,V\nA-B,D\nW-2\nT-Z,U\n0-1\nH-I,K\nS-Y,T\nM-N\nE-F,H\nV-1,W\nC-S,F\nZ-0\nJ-K,M\nO-W\nG-H,J\nB-C,E\nU-0,V\n1-2\nN-O\nF-T,I\nY-Z\nK-L,N\nD-E,G\nI-U,L";

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(Line));

        var lights = await LightsReader.ReadAsync(stream);

        // Act
        Light centerLight = CenterFinder.FindCenter(lights.Values);

        // Assert
        centerLight.Id.Should().Be("I");
    }
    
    
}