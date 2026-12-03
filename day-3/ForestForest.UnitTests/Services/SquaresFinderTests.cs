using AwesomeAssertions;
using Octelys.AdventOfCode.FoggyForest.Services;

namespace Octelys.AdventOfCode.FoggyForest.UnitTests.Services;

public class SquaresFinderTests
{
    [Theory]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void Run_ReturnsExpectedDistance(string instructions, long expectedDistance)
    {
        //  Act.
        var actualDistance = SquaresFinder.Count(instructions);
        
        //  Assert.
        actualDistance.Should().Be(expectedDistance);
    }
    
    [Theory]
    [InlineData("rybryb", "rrbbyy")]
    [InlineData("vrvbvg", "rvvvbg")]
    public void Optimize_ReturnsExpectedDistance(string instructions, string expectedOptimizedInstructions)
    {
        //  Act.
        var actualOptimizedInstructions = SquaresFinder.Optimize(instructions);
        
        //  Assert.
        actualOptimizedInstructions.Should().Be(expectedOptimizedInstructions);
    }
}