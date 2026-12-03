using AwesomeAssertions;
using Octelys.AdventOfCode.DustyShed.Services;

namespace DustyShed.UnitTests.Services;

public class DetectionServiceTests
{
    private readonly DetectionService _service;
        
    public DetectionServiceTests()
    {
        _service = new DetectionService();
    }
    
    [Fact]
    public void FindMostCommonContainers_CommonContainerReturned()
    {
        //  Arrange.
        List<long> ids = [57, 57, 55, 57, 76, 78, 57, 45, 43, 78, 43, 76, 43, 78, 57, 45, 57, 76, 43, 43, 76];
        
        //  Act.
        var commonContainers = _service.FindMostCommonContainers(ids);
        
        //  Assert.
        commonContainers.Should().HaveCount(3);
        commonContainers[0].Should().Be(76);
        commonContainers[1].Should().Be(57);
        commonContainers[2].Should().Be(43);
    }
    
    [Fact]
    public void FindLeastCommonContainers_CommonContainerReturned()
    {
        //  Arrange.
        List<long> ids = [57, 57, 55, 57, 76, 78, 57, 45, 43, 78, 43, 76, 43, 78, 57, 45, 57, 76, 43, 43, 76];
        
        //  Act.
        var commonContainers = _service.FindLeastCommonContainers(ids);
        
        //  Assert.
        commonContainers.Should().HaveCount(3);
        commonContainers[0].Should().Be(78);
        commonContainers[1].Should().Be(55);
        commonContainers[2].Should().Be(45);
    }
}