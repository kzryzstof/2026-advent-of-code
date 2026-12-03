using System.Text;
using AwesomeAssertions;
using Octelys.AdventOfCode.FoggyForest.Entities;
using Octelys.AdventOfCode.FoggyForest.IO;
using Octelys.AdventOfCode.FoggyForest.Services;

namespace Octelys.AdventOfCode.FoggyForest.UnitTests.Services;

public class SquaresFinderTests
{
    private readonly ForestReader _forestReader;
    
    public SquaresFinderTests()
    {
        _forestReader = new ForestReader();
    }
    
    [Theory]
    [InlineData("#...#\n.....\n.....\n.....\n#...#", 1)]
    [InlineData(".#..#\n.....\n.....\n.#..#\n.....", 1)]
    [InlineData(".....\n.....\n.##..\n.##..\n.....", 1)]
    [InlineData("#.###\n.##.#\n##.##\n.#.#.\n.##.#", 1)]
    public async Task Count_ReturnsOneSquare(string map, long expectedCount)
    {
        //  Arrange.
        Stream stream = new MemoryStream(Encoding.UTF8.GetBytes(map));
        Forest forest = await _forestReader.GetForestAsync(stream);
        
        //  Act.
        var actualCount = SquaresFinder.Count(forest);
        
        //  Assert.
        actualCount.Should().Be(expectedCount);
    }
    
    [Theory]
    [InlineData("#..#\n.##.\n.##.\n#..#", 2)]
    [InlineData("#...#\n.....\n..#.#\n.....\n#.#.#", 2)]
    [InlineData("#...#..\n.......\n..#...#\n.......\n#...#..\n.......\n..#...#", 2)]
    [InlineData(".##..\n.##.#\n.....\n#.##.\n..##.", 2)]
    public async Task Count_ReturnsTwoSquares(string map, long expectedCount)
    {
        //  Arrange.
        Stream stream = new MemoryStream(Encoding.UTF8.GetBytes(map));
        Forest forest = await _forestReader.GetForestAsync(stream);
        
        //  Act.
        var actualCount = SquaresFinder.Count(forest);
        
        //  Assert.
        actualCount.Should().Be(expectedCount);
    }
    
    [Theory]
    [InlineData("#.#.#\n.....\n#.#.#\n.....\n#.#.#", 5)]
    public async Task Count_ReturnsFiveSquares(string map, long expectedCount)
    {
        //  Arrange.
        Stream stream = new MemoryStream(Encoding.UTF8.GetBytes(map));
        Forest forest = await _forestReader.GetForestAsync(stream);
        
        //  Act.
        var actualCount = SquaresFinder.Count(forest);
        
        //  Assert.
        actualCount.Should().Be(expectedCount);
    }
    
    [Theory]
    [InlineData("#####\n#####\n#####\n#####\n#####", 30)]
    public async Task Count_ReturnsThirtySquares(string map, long expectedCount)
    {
        //  Arrange.
        Stream stream = new MemoryStream(Encoding.UTF8.GetBytes(map));
        Forest forest = await _forestReader.GetForestAsync(stream);
        
        //  Act.
        var actualCount = SquaresFinder.Count(forest);
        
        //  Assert.
        actualCount.Should().Be(expectedCount);
    }
}