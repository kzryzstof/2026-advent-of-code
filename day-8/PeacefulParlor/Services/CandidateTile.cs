namespace Octelys.AdventOfCode.PeacefulParlor.Services;

public readonly record struct CandidateTile(
    List<ITile> Values
) : ITile
{
    public char Symbol { get; } = '\0';

    public bool Is(ITile tile)
    {
        throw new NotImplementedException();
    }

    public bool IsNot(ITile tile)
    {
        throw new NotImplementedException();
    }

    public bool IsAny(params ITile[] tile)
    {
        throw new NotImplementedException();
    }

    public bool CanConnectVertically()
    {
        throw new NotImplementedException();
    }

    public bool CanConnectHorizontally()
    {
        throw new NotImplementedException();
    }
}