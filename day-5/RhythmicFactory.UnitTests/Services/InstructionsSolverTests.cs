using AwesomeAssertions;
using Octelys.AdventOfCode.RhythmicFactory.Services;

namespace Octelys.AdventOfCode.PerilousPier.UnitTests.Services;

public class InstructionsSolverTests
{
    [Theory]
    [InlineData("rgbrgbrgbr", 3)]
    [InlineData("?rv", 2)]
    [InlineData("o??v???y", 5)]
    [InlineData("??bg?v??", 4)]
    [InlineData("??b?????", 1)]
    [InlineData("???", 1)]
    [InlineData("y???r?", 3)]
    [InlineData("bo?????o", 2)]
    [InlineData("ov", 2)]
    [InlineData("?????rbr", 2)]
    [InlineData("o??", 1)]
    [InlineData("v?", 1)]
    [InlineData("??b?v?", 3)]
    [InlineData("rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r", 16)]
    public void Find_ExpectedCostReturned(
        string barcode,
        int expectedCost)
    {
        //  Act.
        string actualInstruction = InstructionsSolver.Solve(barcode);
        
        //  Assert.
        actualInstruction.Length.Should().Be(expectedCost);
    }
}