using AwesomeAssertions;
using Octelys.AdventOfCode.FulminatingFarmland.Services;

namespace Octelys.AdventOfCode.FulminatingFarmland.UnitTests.Services;

public class ProgramRunnerTests
{
    [Theory]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void Run_ReturnsExpectedDistance(string instructions, long expectedDistance)
    {
        //  Act.
        var actualDistance = ProgramRunner.Run(instructions);
        
        //  Assert.
        actualDistance.Should().Be(expectedDistance);
    }
    
    [Theory]
    [InlineData("rybryb", "rrbbyy")]
    [InlineData("vrvbvg", "rvvvbg")]
    public void Optimize_ReturnsExpectedDistance(string instructions, string expectedOptimizedInstructions)
    {
        //  Act.
        var actualOptimizedInstructions = ProgramRunner.Optimize(instructions);
        
        //  Assert.
        actualOptimizedInstructions.Should().Be(expectedOptimizedInstructions);
    }
}