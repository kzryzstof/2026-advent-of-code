using Octelys.AdventOfCode.PeacefulParlor.Entities;
using Octelys.AdventOfCode.PeacefulParlor.Services;

namespace Octelys.AdventOfCode.PeacefulParlor.IO;

public static class CircuitReader
{
    public static async Task<Circuit> ReadAsync(Stream fileStream)
    {
        using var reader = new StreamReader(fileStream);

        List<List<ITile>> tiles = [];

        do
        {
            var line = await reader.ReadLineAsync();

            if (string.IsNullOrWhiteSpace(line))
            {
                return new Circuit(tiles);
            }

            tiles.Add([.. line.Select(c => new KnownTile(c) as ITile)]);

        } while (true);
    }
}