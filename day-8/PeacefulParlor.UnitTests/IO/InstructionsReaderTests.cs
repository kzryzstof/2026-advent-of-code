// using System.Text;
// using AwesomeAssertions;
// using Octelys.AdventOfCode.PeacefulParlor.Entities;
// using Octelys.AdventOfCode.PeacefulParlor.IO;
//
// namespace Octelys.AdventOfCode.PeacefulParlor.UnitTests.IO;
//
// public class InstructionsReaderTests
// {
//     [Fact]
//     public async Task ReadAsync_EightLocationsReturned()
//     {
//         //  Arrange.
//         const string Line = "A is at 10606,13707\nB is +17,-161 from A\nC is -91,+60 from D\nE is at 10379,13888\nG is +0,-0 from H\nSHOVEL is between F and C\nF is at 9960,13817\nD is between E and B";
//
//         using var stream = new MemoryStream(Encoding.UTF8.GetBytes(Line));
//
//         //  Act.
//         Instructions instructions = await InstructionsReader.ReadAsync(stream);
//         
//         //  Assert.
//         instructions.ByLocationId.Count.Should().Be(8);
//         
//         instructions.ByLocationId.Should().Contain(l => l.Value.LocationId == "A");
//         instructions.ByLocationId.First(l => l.Value.LocationId == "A").Value.Instructions[0].Should().BeOfType<KnownInstruction>();
//         instructions.ByLocationId.First(l => l.Value.LocationId == "A").Value.Instructions[0].Should().Be(new KnownInstruction(10606, 13707));
//         
//         instructions.ByLocationId.Should().Contain(l => l.Value.LocationId == "B");
//         instructions.ByLocationId.First(l => l.Value.LocationId == "B").Value.Instructions[0].Should().BeOfType<OffsetFromInstruction>();
//         instructions.ByLocationId.First(l => l.Value.LocationId == "B").Value.Instructions[0].Should().Be(new OffsetFromInstruction("A", new Offset(17, -161)));
//         
//         instructions.ByLocationId.Should().Contain(l => l.Value.LocationId == "C");
//         instructions.ByLocationId.First(l => l.Value.LocationId == "C").Value.Instructions[0].Should().BeOfType<OffsetFromInstruction>();
//         instructions.ByLocationId.First(l => l.Value.LocationId == "C").Value.Instructions[0].Should().Be(new OffsetFromInstruction("D", new Offset(-91, 60)));
//         
//         instructions.ByLocationId.Should().Contain(l => l.Value.LocationId == "D");
//         instructions.ByLocationId.First(l => l.Value.LocationId == "D").Value.Instructions[0].Should().BeOfType<BetweenInstruction>();
//         instructions.ByLocationId.First(l => l.Value.LocationId == "D").Value.Instructions[0].Should().Be(new BetweenInstruction("E", "B"));
//         
//         instructions.ByLocationId.Should().Contain(l => l.Value.LocationId == "E");
//         instructions.ByLocationId.First(l => l.Value.LocationId == "E").Value.Instructions[0].Should().BeOfType<KnownInstruction>();
//         instructions.ByLocationId.First(l => l.Value.LocationId == "E").Value.Instructions[0].Should().Be(new KnownInstruction(10379, 13888));
//
//         instructions.ByLocationId.Should().Contain(l => l.Value.LocationId == "F");
//         instructions.ByLocationId.First(l => l.Value.LocationId == "F").Value.Instructions[0].Should().BeOfType<KnownInstruction>();
//         instructions.ByLocationId.First(l => l.Value.LocationId == "F").Value.Instructions[0].Should().Be(new KnownInstruction(9960, 13817));
//         
//         instructions.ByLocationId.Should().Contain(l => l.Value.LocationId == "G");
//         instructions.ByLocationId.First(l => l.Value.LocationId == "G").Value.Instructions[0].Should().BeOfType<OffsetFromInstruction>();
//         
//         instructions.ByLocationId.Should().Contain(l => l.Value.LocationId == "SHOVEL");
//         instructions.ByLocationId.First(l => l.Value.LocationId == "SHOVEL").Value.Instructions[0].Should().BeOfType<BetweenInstruction>();
//         instructions.ByLocationId.First(l => l.Value.LocationId == "SHOVEL").Value.Instructions[0].Should().Be(new BetweenInstruction("F", "C"));
//     }
//
// }