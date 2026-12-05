using AwesomeAssertions;
using Octelys.AdventOfCode.PerilousPier.Services;

namespace Octelys.AdventOfCode.PerilousPier.UnitTests.Services;

public class WildcardExpanderTests
{
    [Fact]
    public void Expand_WildcardsReturned()
    {
        //  Arrange.
        var instruction = "r?g";
        var expectedCombinations = new List<string>
        {
            "rrg",
            "rog",
            "ryg",
            "rbg",
            "rgg",
            "rvg"
        };

        //  Act.
        var actualCombinations = WildcardExpander.EnumerateVariants(instruction).ToList();

        //  Assert.
        actualCombinations.Should().BeEquivalentTo(expectedCombinations);
    }
}