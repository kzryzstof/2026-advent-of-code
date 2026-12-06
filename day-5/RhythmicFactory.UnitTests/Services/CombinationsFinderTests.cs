using System.Text;
using Octelys.AdventOfCode.RhythmicFactory.IO;
using Octelys.AdventOfCode.RhythmicFactory.Services;

namespace Octelys.AdventOfCode.RhythmicFactory.UnitTests.Services;

public class CombinationsFinderTests
{
    [Theory]
    [InlineData("[9] [*9] [/2] [1->9] [oct] [bksp]")]
    public void Test_(string line)
    {
        //  Arrange.
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(line));
        var buttons = ButtonsReader.ReadAsync(stream);
        
        //  Act.
        var combinations = CombinationsFinder.FindCombinations(buttons);
    }
}