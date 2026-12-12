using System.Diagnostics;

namespace Octelys.AdventOfCode.LavaFlows.Entities;

[DebuggerDisplay("{Id}")]
public sealed class Location
(
    string id,
    ICoordinates coordinates
)
{
    private readonly IList<ICoordinates> _coordinates = [coordinates];

    public IReadOnlyList<ICoordinates> Coordinates => _coordinates.AsReadOnly();
    
    public bool IsKnown => Coordinates.Any(c => c is KnownCoordinates);
    
    public KnownCoordinates KnownCoordinates => (KnownCoordinates)Coordinates.Single(c => c is KnownCoordinates);

    public string Id { get; } = id;

    public bool References(string locationId)
    {
        return _coordinates.Any(c => c.References(locationId));
    }

    public void Add(ICoordinates coordinates)
    {
        _coordinates.Add(coordinates);
    }
    
    public override string ToString()
    {
        return Coordinates?.ToString() ?? "No Coordinates";
    }

    public KnownCoordinates Resolve(Instructions instructions)
    {
        if (IsKnown)
        {
            return (KnownCoordinates)Coordinates.First(c => c is KnownCoordinates);
        }

        foreach (ICoordinates coordinates in Coordinates)
        {
            var knownCoordinates = coordinates.Resolve(instructions);

            if (knownCoordinates is KnownCoordinates kc)
            {
                _coordinates.Add(kc);
                return kc;
            }
        }

        throw new InvalidOperationException("Could not resolve coordinates");
    }
}