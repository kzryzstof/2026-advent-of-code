namespace Octelys.AdventOfCode.PeacefulParlor.Services;

public interface ITile
{
    bool Is(ITile tile);
    
    bool IsNot(ITile tile);
    
    bool IsAny(params ITile[] tile);
    
    bool CanConnectVertically();

    bool CanConnectHorizontally();
}