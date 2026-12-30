// using System.Text;
// using AwesomeAssertions;
// using Octelys.AdventOfCode.PeacefulParlor.Entities;
// using Octelys.AdventOfCode.PeacefulParlor.IO;
// using Octelys.AdventOfCode.PeacefulParlor.Services;
//
// namespace Octelys.AdventOfCode.PeacefulParlor.UnitTests.Services;
//
// public class UnusedLocationDetectorTests
// {
//     [Fact]
//     public async Task DetectUnusedLocations_UnusedLocationReturned()
//     {
//         //  Arrange.
//         const string Line =
//             "A is at 10606,13707\nB is +17,-161 from A\nC is -91,+60 from D\nE is at 10379,13888\nG is +0,-0 from H\nSHOVEL is between F and C\nF is at 9960,13817\nD is between E and B";
//
//         using var stream = new MemoryStream(Encoding.UTF8.GetBytes(Line));
//
//         Instructions instructions = await InstructionsReader.ReadAsync(stream);
//         
//         //  Act.
//         var unusedLocations = UnusedLocationDetector.DetectUnusedLocations(instructions, Constants.ShovelLocation);
//         
//         //  Assert.
//         unusedLocations.Count.Should().Be(1);
//         unusedLocations.Should().Contain("G");
//     }
// }