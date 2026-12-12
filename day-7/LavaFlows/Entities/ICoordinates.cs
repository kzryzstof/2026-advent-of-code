namespace Octelys.AdventOfCode.LavaFlows.Entities;

public interface ICoordinates
{
    bool References(string locationId);
    
    void Resolve(Instructions instructions, Location location);
}