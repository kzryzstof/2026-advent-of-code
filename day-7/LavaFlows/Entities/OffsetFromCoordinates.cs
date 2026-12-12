namespace Octelys.AdventOfCode.LavaFlows.Entities;

public readonly record struct OffsetFromCoordinates
(
    string FromId,
    Offset Offset
) : ICoordinates
{
    public void Resolve(Instructions instructions, Location location)
    {
        throw new NotImplementedException();
    }
}