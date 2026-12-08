namespace Octelys.AdventOfCode.ObscuredAirfield.Handlers;

public sealed class BackspaceButton : Button
{
    public override long Press(long screen)
    {
        var textScreen = screen.ToString();

        if (textScreen.Length <= 1)
        {
            return 0;
        }

        return long.Parse(textScreen[..^1]);
    }
    
    public override string ToString()
    {
        return "[Back]";
    }
}