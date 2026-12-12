namespace Octelys.AdventOfCode.LavaFlows.Entities;

public interface ICoordinates
{
    bool References(string locationId);
    
    ICoordinates Resolve(Instructions instructions);
}