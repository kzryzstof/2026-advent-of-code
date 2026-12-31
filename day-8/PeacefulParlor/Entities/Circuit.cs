using System.Text;
using Octelys.AdventOfCode.PeacefulParlor.Services;

namespace Octelys.AdventOfCode.PeacefulParlor.Entities;

public sealed class Circuit
{
    //  Number of tiles that are not obstructions in the circuit.
    //  This is used to validate that all tiles have been repaired.
    private readonly uint _expectedTiles;
    
    public List<List<ITile>> Tiles { get; }
    
    public uint Height => (uint)Tiles.Count;
    
    public uint Width => (uint)Tiles[0].Count;
    
    public ITile this[uint row, uint column]
    {
        get => Tiles[(int)row][(int)column];
        set => Tiles[(int)row][(int)column] = value;
    }
    
    public ITile this[Location location]
    {
        get => Tiles[(int)location.Row][(int)location.Column];
    }
    
    public Circuit(List<List<ITile>> tiles)
    {
        Tiles = tiles;
        
        _expectedTiles = (uint)Tiles
            .Count(t => !t.Any(t2 => t2.IsNot(Octelys.AdventOfCode.PeacefulParlor.Entities.Tiles.Obstacle)));
    }
    
    public Circuit Clone()
    {
        var clonedTiles = Tiles.Select(row => row.ToList()).ToList();
        return new Circuit(clonedTiles);
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        
        sb.AppendLine($"Circuit: {Height} rows, {Width} columns");
        
        foreach (var row in Tiles)
        {
            sb.AppendLine(string.Join("", row.Select(tile => tile.ToString())));
        }

        return sb.ToString();
    }
    
    public bool IsClosedLoopValid()
    {
        List<Location> visitedLocations = [];
        
        Location firstLocation = new Location(0,0);
        
        ITile firstTile = this[firstLocation];
        visitedLocations.Add(firstLocation);
        
        Location currentLocation = firstLocation;
        ITile current = firstTile;
        TileDirection? previousDirection = null;
        
        do
        {
            if (!TileConnections.Required.TryGetValue(current, out var requiredConnections))
            {
                throw new ArgumentException(
                    "TileConnections.Required does not contain the required connections for the test tile.");
            }

            TileDirection? ignoredDirection = null;
            
            if (previousDirection is not null)
            {
                switch(previousDirection)
                {
                    case TileDirection.Above:
                        ignoredDirection = TileDirection.Below;
                        break;
                    case TileDirection.Below:
                        ignoredDirection = TileDirection.Above;
                        break;
                    case TileDirection.Left:
                        ignoredDirection = TileDirection.Right;
                        break;
                    case TileDirection.Right:
                        ignoredDirection = TileDirection.Left;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
            
            var nextDirection = ignoredDirection is not null ? requiredConnections.FirstOrDefault(r => r != ignoredDirection) : requiredConnections[0];
            currentLocation = currentLocation.Next(nextDirection);
            previousDirection = nextDirection;

            if (visitedLocations.Contains(currentLocation) /* AND ALL LOCATION HAVE NOT BEEN VISITED */)
            {
                return false;
            }
            
            visitedLocations.Add(currentLocation);

            current = this[currentLocation];

            if (current.IsDamaged)
            {
                return true;
            }

        } while(!currentLocation.Equals(firstLocation) && visitedLocations.Count < _expectedTiles);

        return true;
    }
}