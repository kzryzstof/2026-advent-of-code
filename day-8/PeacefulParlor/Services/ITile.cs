using Octelys.AdventOfCode.PeacefulParlor.Entities;

namespace Octelys.AdventOfCode.PeacefulParlor.Services;

public interface ITile
{
    bool IsDamaged { get; }
    
    bool IsObstacle { get; }
    
    bool Is(ITile tile);
    
    bool IsNot(ITile tile);
    
    bool IsAny(params ITile[] tile);

    ConnectionRequirement GetRequiredConnection(TileDirection direction);
    
    bool CanConnectVertically();

    bool CanConnectHorizontally();
}