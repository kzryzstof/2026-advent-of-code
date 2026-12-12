namespace Octelys.AdventOfCode.LavaFlows.Entities;

public readonly record struct BetweenCoordinates
(
    string FromId,
    string ToId
) : ICoordinates
{
    public void Resolve(Instructions instructions, Location location)
    {
        throw new NotImplementedException();
    }
}