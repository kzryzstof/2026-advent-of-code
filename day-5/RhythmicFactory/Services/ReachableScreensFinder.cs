using Octelys.AdventOfCode.RhythmicFactory.Entities;
using Octelys.AdventOfCode.RhythmicFactory.Handlers;

namespace Octelys.AdventOfCode.RhythmicFactory.Services;

public static class ReachableScreensFinder
{
    public static IDictionary<long, List<ButtonsSequence>> FindReachableScreens(IReadOnlyList<IAction> actions)
    {
        Dictionary<long, List<ButtonsSequence>> combinations = new();

        foreach (IAction firstButton in actions)
        foreach (IAction secondButton in actions)
        foreach (IAction thirdButton in actions)
        {
            var screen = firstButton.Execute(0);
            screen = secondButton.Execute(screen);
            screen = thirdButton.Execute(screen);

            var buttonsSequence = new ButtonsSequence
            (
                screen,
                new List<IAction>
                {
                    firstButton,
                    secondButton,
                    thirdButton
                }
            );

            if (!combinations.ContainsKey(screen)) combinations.Add(screen, []);

            combinations.TryGetValue(screen, out var existingSequences);
            existingSequences!.Add(buttonsSequence);
        }

        return combinations
            .OrderBy(c => c.Key)
            .ToDictionary(c => c.Key, c => c.Value);
    }
}