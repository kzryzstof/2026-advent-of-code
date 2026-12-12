namespace Octelys.AdventOfCode.LavaFlows.Entities;

public interface ICoordinates
{
    void Resolve(Instructions instructions, Location location);
}