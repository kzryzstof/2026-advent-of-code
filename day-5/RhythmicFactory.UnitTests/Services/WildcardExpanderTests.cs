using AwesomeAssertions;
using Octelys.AdventOfCode.RhythmicFactory.Services;

namespace Octelys.AdventOfCode.PerilousPier.UnitTests.Services;

public class WildcardExpanderTests
{
    [Fact]
    public void Expand_WildcardsReturned()
    {
        //  Arrange.
        var barcode = "r?yrvy";
        var instruction = "r?g";
        var expectedCombinations = new List<string>
        {
            "rvg"
        };

        //  Act.
        var actualCombinations = WildcardExpander
            .EnumerateVariants(barcode, instruction)
            .ToList();

        //  Assert.
        actualCombinations.Should().BeEquivalentTo(expectedCombinations);
    }
}