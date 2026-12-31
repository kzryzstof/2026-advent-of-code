using Octelys.AdventOfCode.PeacefulParlor.Entities;

namespace Octelys.AdventOfCode.PeacefulParlor.Services;

public readonly record struct DamagedTile(
    List<ITile> Values
) : ITile
{
    public bool Is(ITile tile)
    {
        if (tile.Is(Tiles.Obstruction))
        {
            return false;
        }
        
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
    
    public ConnectionRequirement GetRequiredConnection(TileDirection direction)
    {
        bool allRequired = true;
        bool allNotRequired = true;
        
        foreach (ITile tile in Values)
        {
            if (!TileConnections.Required.TryGetValue(tile, out var tileRequiredConnections))
            {
                throw new ArgumentException(
                    "TileConnections.Required does not contain the required connections for the test tile.");
            }

            var isRequired = tileRequiredConnections.Contains(direction);
            allRequired &= isRequired;
            allNotRequired &= !isRequired;
        }

        return allRequired ? ConnectionRequirement.Required : allNotRequired ? ConnectionRequirement.NotRequired : ConnectionRequirement.Unknown;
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