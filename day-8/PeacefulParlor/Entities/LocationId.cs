namespace Octelys.AdventOfCode.PeacefulParlor.Entities;

public sealed class LocationId
{
    private readonly string _value;
    
    public LocationId(string value)
    {
        _value = value;
    }
    
    public override string ToString() => _value;

    public static bool operator ==(LocationId left, LocationId right)
    {
        return left.Equals(right);
    }
    
    public static bool operator !=(LocationId left, LocationId right)
    {
        return !left.Equals(right);
    }
    
    public override bool Equals(object? obj)
    {
        if (obj is not LocationId otherId)
        {
            return false;
        }

        if (string.Equals(_value, otherId._value, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return false;
    }
    
    public override int GetHashCode()
    {
        return _value.GetHashCode(StringComparison.OrdinalIgnoreCase);
    }
}