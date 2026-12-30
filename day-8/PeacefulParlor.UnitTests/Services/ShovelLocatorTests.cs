// using System.Text;
// using AwesomeAssertions;
// using Octelys.AdventOfCode.PeacefulParlor.Entities;
// using Octelys.AdventOfCode.PeacefulParlor.IO;
// using Octelys.AdventOfCode.PeacefulParlor.Services;
//
// namespace Octelys.AdventOfCode.PeacefulParlor.UnitTests.Services;
//
// public class ShovelLocatorTests
// {
//     [Fact]
//     public async Task Locate_ShovelLocated()
//     {
//         //  Arrange.
//         const string Line =
//             "A is at 10606,13707\nB is +17,-161 from A\nC is -91,+60 from D\nE is at 10379,13888\nG is +0,-0 from H\nSHOVEL is between F and C\nF is at 9960,13817\nD is between E and B";
//
//         using var stream = new MemoryStream(Encoding.UTF8.GetBytes(Line));
//
//         Instructions instructions = await InstructionsReader.ReadAsync(stream);
//         
//         var unusedLocations = UnusedLocationDetector.DetectUnusedLocations(instructions, Constants.ShovelLocation);
//
//         var usedLocations = new Instructions(
//             instructions
//                 .ByLocationId
//                 .Where(l => !unusedLocations.Contains(l.Key))
//                 .Select(l => l.Value)
//                 .ToList());
//         
//         //  Act.
//         KnownInstruction? shovelLocation = ShovelLocator.Locate(usedLocations);
//         
//         //  Assert.
//         shovelLocation.Should().NotBeNull();
//         shovelLocation.Should().Be(new KnownInstruction(10185, 13797));
//     }
// }