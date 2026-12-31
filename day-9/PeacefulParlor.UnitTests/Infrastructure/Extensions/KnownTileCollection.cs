using Octelys.AdventOfCode.PeacefulParlor.Services;

namespace Octelys.AdventOfCode.PeacefulParlor.UnitTests.Infrastructure.Extensions;

public static class KnownTileCollection
{
    public static List<List<ITile>> ToTiles(
        this List<List<KnownTile>> knownTiles)
    {
        return [.. knownTiles.Select(t => t.Select(t => (ITile)t).ToList())];
    }
}