using Octelys.AdventOfCode.RhythmicFactory.Handlers;

namespace Octelys.AdventOfCode.RhythmicFactory.Services;

public static class ReachableScreensFinder
{
    public static ICollection<long> FindReachableScreens(
        IReadOnlyList<IButton> availableButtons)
    {
        var uniqueValues = new HashSet<long>(
            PressButtons(availableButtons, [], 0));
        
        Console.WriteLine($"Unique values: {uniqueValues.Count}");
        
        return uniqueValues;
    }

    private static IEnumerable<long> PressButtons(
        IReadOnlyList<IButton> availableButtons,
        List<IButton> pressedButtons,
        int currentButtonNumber)
    {
        if (IsLastButtonPressed(availableButtons, currentButtonNumber))
        {
            //  Stops recursion when all buttons have been pressed at least once.
            yield break;
        }
        
        List<IButton> newPressedButtons = [.. pressedButtons];
        
        foreach (IButton buttonPress in availableButtons)
        {
            AddOrReplaceButtonPress(newPressedButtons, buttonPress, currentButtonNumber);
            
            yield return ComputeNumberOnScreen(newPressedButtons);

            foreach (var screen in PressButtons(
                         availableButtons,
                         newPressedButtons,
                         GetNextButtonNumber(currentButtonNumber)))
            {
                yield return screen;
            }
        }
    }

    private static int GetNextButtonNumber(
        int currentButtonNumber)
    {
        return currentButtonNumber + 1;
    }

    private static void AddOrReplaceButtonPress(
        List<IButton> pressedButtonActions,
        IButton button,
        int currentButtonNumber)
    {
        if (currentButtonNumber == pressedButtonActions.Count)
        {
            pressedButtonActions.Add(button);
        }
        else
        {
            pressedButtonActions[currentButtonNumber] = button;
        }
    }

    private static bool IsLastButtonPressed(
        IReadOnlyList<IButton> actions,
        int currentButtonNumber)
    {
        return currentButtonNumber >= 2 * actions.Count;
    }

    private static long ComputeNumberOnScreen(
        List<IButton> pressedButtons)
    {
        if (pressedButtons.Count == 0)
        {
            return 0;
        }

        var screen = pressedButtons[0].Execute(0);

        for (var pressedNumber = 1; pressedNumber < pressedButtons.Count; pressedNumber++)
        {
            IButton button = pressedButtons[pressedNumber];
            screen = button.Execute(screen);
        }

        return screen;
    }
}