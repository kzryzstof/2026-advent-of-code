using System.Text;
using AwesomeAssertions;
using Octelys.AdventOfCode.PeacefulParlor.Entities;
using Octelys.AdventOfCode.PeacefulParlor.IO;
using Octelys.AdventOfCode.PeacefulParlor.Services;

namespace Octelys.AdventOfCode.PeacefulParlor.UnitTests.Services;

public class BarrelOfQuantumUncertaintyLocatorTests
{
    [Fact]
    public async Task Locate_MidpointDependsOnItsOwnOffset_BarrelLocated()
    {
        //  Arrange.
        var instructions = await ReadAsync("""
            X is between B and C
            B is +10,+20 from X
            C is at 100,200
            """);

        //  Act.
        var barrel = BarrelOfQuantumUncertaintyLocator.Locate(instructions);

        //  Assert.
        barrel.Should().BeEquivalentTo(new { X = 110L, Y = 220L });
    }

    [Fact]
    public async Task Locate_CycleHasNoAnchor_NullReturned()
    {
        //  Arrange.
        var instructions = await ReadAsync("""
            X is +10,+20 from B
            B is -10,-20 from X
            """);

        //  Act.
        var barrel = BarrelOfQuantumUncertaintyLocator.Locate(instructions);

        //  Assert.
        barrel.Should().BeNull();
    }

    [Fact]
    public async Task Locate_OriginalPuzzleContainsCycles_BarrelLocated()
    {
        //  Arrange.
        using var stream = typeof(Instructions).Assembly
            .GetManifestResourceStream("Octelys.AdventOfCode.PeacefulParlor.Resources.input.txt")!;
        var instructions = new Instructions([.. await InstructionsReader.ReadAsync(stream)]);

        //  Act.
        var barrel = BarrelOfQuantumUncertaintyLocator.Locate(instructions);

        //  Assert.
        barrel.Should().BeEquivalentTo(new { X = 14259L, Y = 14236L });
    }

    private static async Task<Instructions> ReadAsync(string input)
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(input));
        return new Instructions([.. await InstructionsReader.ReadAsync(stream)]);
    }
}
