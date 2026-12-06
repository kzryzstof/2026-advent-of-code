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
        var line = "[9] [*9] [/2] [1->9] [oct] [bksp]";
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(line));
        var buttons = await ButtonsReader.ReadAsync(stream);

        //  Act.
        var combinations = ReachableScreensFinder.FindReachableScreens(buttons);

        //  Assert.
        var expectedValuesSet = new HashSet<long>([
            0, 1, 2, 4, 5, 8, 9, 11, 13, 36, 40, 49, 81, 89, 99, 119, 121, 143, 729, 819, 891, 999
        ]);

        combinations
            .Keys
            .Should()
            .BeEquivalentTo(expectedValuesSet);

        combinations
            .Sum(c => c.Key)
            .Should()
            .Be(4268);
    }
}