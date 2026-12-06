using Octelys.AdventOfCode.RhythmicFactory.Handlers;

namespace Octelys.AdventOfCode.RhythmicFactory.IO;

public static class ButtonsReader
{
    public static async Task<IReadOnlyList<IButton>> ReadAsync(Stream fileStream)
    {
        using var reader = new StreamReader(fileStream);

        var line = await reader.ReadToEndAsync();

        var buttons = line.Split(" ", StringSplitOptions.RemoveEmptyEntries);

        return
        [
            .. buttons.Select(ActionFactory.Create)
        ];
    }
}