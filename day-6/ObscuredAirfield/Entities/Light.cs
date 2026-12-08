namespace Octelys.AdventOfCode.ObscuredAirfield.Entities;

/*
A--D--G--J--M--P
|  |  |  |  |  |
B--E--H--K--N--Q
|  |  |  |  |  |
C--F--I--L--O--R
|  |  |  |  |  |
S--T--U--V--W--X
|  |  |  |  |  |
Y--Z--0--1--2--3
*/

/*
 A--D               D (0)
 (0)--(0)           |
                    E (0)
 
 B--E
 (0)--(0)
 
 
 
 
 */


public sealed class Light(string id)
{
    public string Id { get; } = id;

    public bool IsBorder  => _connectedTo.Count < 4;
    
    private readonly List<Light> _connectedTo = [];
    
    public uint DistanceToBorder { get; private set; }
    
    public bool IsCentered => _connectedTo.Count == 4;
    
    public IReadOnlyList<Light> Connections => _connectedTo.AsReadOnly();

    public void ConnectTo(Light light)  
    {
        bool isBorderBeforeConnection = IsBorder;
        
        if (_connectedTo.Contains(light))
        {
            return;
        }

        _connectedTo.Add(light);

        if (isBorderBeforeConnection && !IsBorder)
        {
            DistanceToBorder++;
        }

        light.ConnectTo(this);
    }
    
}