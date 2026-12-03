namespace Octelys.AdventOfCode.DustyShed.Services;

public class DetectionService
{
    public IReadOnlyList<long> FindMostCommonContainers(IEnumerable<long> allContainers)
    {
        return allContainers
            .GroupBy(containerId => containerId)
            .Select(group => new { ContainerId = group.Key, Count = group.ToList().Count})
            .OrderByDescending(group => group.Count)
            .Take(3)
            .OrderByDescending(group => group.ContainerId)
            .Select(group => group.ContainerId)
            .ToList();
    }
    
    public IReadOnlyList<long> FindLeastCommonContainers(IEnumerable<long> allContainers)
    {
        return allContainers
            .GroupBy(containerId => containerId)
            .Select(group => new { ContainerId = group.Key, Count = group.ToList().Count})
            .OrderBy(group => group.Count)
            .Take(3)
            .OrderByDescending(group => group.ContainerId)
            .Select(group => group.ContainerId)
            .ToList();
    }
}