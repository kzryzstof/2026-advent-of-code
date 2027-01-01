using AwesomeAssertions;
using Octelys.AdventOfCode.WordPass.Entities;
using Octelys.AdventOfCode.WordPass.Services;

namespace Octelys.AdventOfCode.WordPass.UnitTests.Services;

public class PasswordGeneratorTests
{
    [Fact]
    public void Generate_ShouldReturnExpectedPassword()
    {
        // Arrange
        var parameters = new Parameters("abcde", 60, 8);

        // Act
        var password = PasswordGenerator.Generate2(parameters);

        // Assert
        password.Should().Be("dceacbed");
    }
}