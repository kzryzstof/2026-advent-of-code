using Octelys.AdventOfCode.PeacefulParlor.Entities;

namespace Octelys.AdventOfCode.PeacefulParlor.IO;

public static class CircuitReader
{
    public static async Task<Circuit> ReadAsync(Stream fileStream)
    {
        using var reader = new StreamReader(fileStream);

        List<List<char>> tiles = [];

        do
        {
            var line = await reader.ReadLineAsync();

            if (string.IsNullOrWhiteSpace(line))
            {
                return new Circuit(tiles);
            }

            tiles.Add([.. line]);

        } while (true);
    }
}