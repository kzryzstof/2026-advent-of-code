using System.Text;
using AwesomeAssertions;
using Octelys.AdventOfCode.ObscuredAirfield.IO;

namespace Octelys.AdventOfCode.ObscuredAirfield.UnitTests.IO;

public class LightsReaderTests
{
    [Fact]
    public async Task ReadAsync_NineLightsReturned()
    {
        //  Arrange.
        const string Line = "7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3";

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(Line));

        //  Act.
        var lights = await LightsReader.ReadAsync(stream);
        
        //  Assert.
        lights.Count.Should().Be(9);
        
        lights
            .Max(light => light.Value.Connections.Count)
            .Should()
            .Be(4);
    }

    [Fact]
    public async Task ReadAsync_ThirtyLightsReturned()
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
        const string Line =
            "A-D,B\nD-G,E\nG-J,H\nJ-M,K\nM-P,N\nP-Q\n" +
            "B-E,C\nE-H,F\nH-K,I\nK-N,L\nN-Q,O\nQ-R\n" +
            "C-F,S\nF-I,T\nI-L,U\nL-O,V\nO-R,W\nR-X\n" +
            "S-T,Y\nT-U,Z\nU-V,0\nV-W,1\nW-X,2\nX-3\n" +
            "Y-Z\nZ-0\n0-1\n1-2\n2-3";

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(Line));

        //  Act.
        var lights = await LightsReader.ReadAsync(stream);

        //  Assert.
        lights.Count.Should().Be(30);

        lights
            .Max(light => light.Value.Connections.Count)
            .Should()
            .Be(4);
    }

    [Fact]
    public async Task ReadAsync_TwentyFiveLightsReturned()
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
        const string Line =
            "L-O,V\nA-B,D\nW-2\nT-Z,U\n0-1\nH-I,K\nS-Y,T\nM-N\n" +
            "E-F,H\nV-1,W\nC-S,F\nZ-0\nJ-K,M\nO-W\nG-H,J\nB-C,E\n" +
            "U-0,V\n1-2\nN-O\nF-T,I\nY-Z\nK-L,N\nD-E,G\nI-U,L";

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(Line));

        //  Act.
        var lights = await LightsReader.ReadAsync(stream);

        //  Assert.
        lights.Count.Should().Be(25);

        lights
            .Max(light => light.Value.Connections.Count)
            .Should()
            .Be(4);
    }
}