using System.Text;
using AwesomeAssertions;
using Octelys.AdventOfCode.RhythmicFactory.IO;
using Octelys.AdventOfCode.RhythmicFactory.Services;

namespace Octelys.AdventOfCode.RhythmicFactory.UnitTests.Services;

public class ReachableScreensFinderTests
{
    [Fact]
    public async Task FindReachableScreens_LineIsTheExample_CorrectCombinationsReturned()
    {
        //  Arrange.
        const string Line = "[9] [*9] [/2] [1->9] [oct] [bksp]";

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(Line));

        var buttons = await ButtonsReader.ReadAsync(stream);

        //  Act.
        var combinations = ReachableScreensFinder.FindReachableScreens(buttons);

        //  Assert.
        combinations
            .Sum()
            .Should()
            .Be(35332647L);
    }
}