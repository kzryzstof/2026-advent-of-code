namespace Octelys.AdventOfCode.LavaFlows.Entities;

public readonly record struct KnownCoordinates
(
    long X,
    long Y
) : ICoordinates
{
    public void Resolve(Instructions instructions, Location location)
    {
        throw new NotImplementedException();
    }
}
