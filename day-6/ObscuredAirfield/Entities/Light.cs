using System.Diagnostics;

namespace Octelys.AdventOfCode.ObscuredAirfield.Entities;

[DebuggerDisplay("Id = {Id} | Depth = {Depth} | [{ObjectCoordinates}")]
public sealed class Light(string id)
{
    public string Id { get; } = id;

    public bool IsBorder  => _connectedTo.Count < 4;
    
    private readonly List<Light> _connectedTo = [];

    public uint Depth { get; set; } = Constants.UnassignedDepth;
    
    public IReadOnlyList<Light> Connections => _connectedTo.AsReadOnly();

    public Coordinates? WorldCoordinates { get; set; }
    
    public Coordinates? ObjectCoordinates { get; set; }

    public bool IsCorner
    {
        get
        {
            return (Depth == 1 && _connectedTo.Count == 2)
                || (Depth >= 1 && _connectedTo.Count(l => l.ObjectCoordinates is null) <= 1);
        }
    } 

    public bool TryGetNextLightToMap(uint depth, out Light? nextLight)
    {
        nextLight = _connectedTo
            .Where(light => light.Depth == depth)
            .FirstOrDefault(light => light.ObjectCoordinates is null);
            
        return nextLight is not null;
    }
    
    public bool IsConnectedTo(uint depth)
    {
        return _connectedTo.Any(light => light.Depth == depth);
    }

    public void ConnectTo(Light light)  
    {
        if (_connectedTo.Contains(light))
        {
            return;
        }

        _connectedTo.Add(light);
        light.ConnectTo(this);
    }
}