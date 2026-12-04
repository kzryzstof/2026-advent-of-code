using System.Text;
using AwesomeAssertions;
using Octelys.AdventOfCode.PerilousPier.Entities;
using Octelys.AdventOfCode.PerilousPier.IO;
using Octelys.AdventOfCode.PerilousPier.Services;

namespace Octelys.AdventOfCode.PerilousPier.UnitTests.Services;

public class InstructionGeneratorTests
{
    [Theory]
    [InlineData("rgbrgbrgbr", 3, "rbgr")]
    [InlineData("?rv", 2, "vr")]
    [InlineData("o??v???y", 5, "ovyvo")]
    [InlineData("??bg?v??", 4, "bvbg")]
    [InlineData("??b?????", 1, "b")]
    //  This one depends on the implementation of the algorithm.
    [InlineData("???", 1, "r")]
    public async Task Count_ReturnsOneSquare(
        string barcode,
        long expectedCost,
        string expectedInstruction)
    {
        //  Act.
        (string actualInstruction, long actualCost) = InstructionGenerator.Find(barcode);
        
        //  Assert.
        actualCost.Should().Be(expectedCost);
        actualInstruction.Should().Be(expectedInstruction);
    }
}