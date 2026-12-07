using Octelys.AdventOfCode.RhythmicFactory.Handlers;

namespace Octelys.AdventOfCode.RhythmicFactory.Services;

public static class ReachableScreensFinder
{
    public static ICollection<long> FindReachableScreens
    (
        IReadOnlyList<IButton> availableButtons
    )
    {
        var uniqueValues = new HashSet<long>([0]);
        
        var currentUniqueValuesCount = uniqueValues.Count;
        var latestUniqueValuesCount = 0;

        while (currentUniqueValuesCount != latestUniqueValuesCount)
        {
            var newResults = new HashSet<long>();

            foreach (var uniqueScreenValue in uniqueValues)
            {
                foreach (IButton button in availableButtons)
                {
                    newResults.Add(button.Press(uniqueScreenValue));
                }
            }

            foreach (var newResult in newResults)
            {
                uniqueValues.Add(newResult);
            }

            latestUniqueValuesCount = currentUniqueValuesCount;
            currentUniqueValuesCount = uniqueValues.Count;
        }

        Console.WriteLine($"Unique values: {uniqueValues.Count}");
        
        return uniqueValues;
    }
}