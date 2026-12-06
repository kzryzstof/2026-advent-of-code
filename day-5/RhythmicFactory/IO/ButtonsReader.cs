using Octelys.AdventOfCode.RhythmicFactory.Handlers;

namespace Octelys.AdventOfCode.RhythmicFactory.IO;

public static class ButtonsReader
{
    public static async Task<IReadOnlyList<IAction>> ReadAsync(Stream fileStream)
    {
        using var reader = new StreamReader(fileStream);

        var line = await reader.ReadToEndAsync();

        var buttons = line.Split(" ", StringSplitOptions.RemoveEmptyEntries);
        
        List<IAction> actions = [];
        
        foreach(var button in buttons)
        {
            IAction action = ActionFactory.Create(button);

            actions.Add(action);
        }

        return actions;
    }
}