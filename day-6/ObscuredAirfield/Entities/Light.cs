namespace Octelys.AdventOfCode.ObscuredAirfield.Entities;

public sealed class Light(string id)
{
    public string Id { get; } = id;

    public bool IsBorder  => _connectedTo.Count < 4;
    
    private readonly List<Light> _connectedTo = [];

    public uint Depth { get; set; } = Constants.UnassignedDepth;
    
    public IReadOnlyList<Light> Connections => _connectedTo.AsReadOnly();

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