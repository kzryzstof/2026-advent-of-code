using System.Drawing;
using System.Text.RegularExpressions;
using Octelys.AdventOfCode.PerilousPier.Entities;

namespace Octelys.AdventOfCode.PerilousPier.Services;

public static class BarcodeMatcher
{
    public static bool IsCompatible(string barcode, int index, string instruction)
    {
        var length = Math.Min(barcode.Length - index, instruction.Length);
        
        var barcodePart = barcode.Substring(index, length);
        
        var regex = new Regex($"^{barcodePart.Replace(Colors.Wildcard.ToString(), $"[{Colors.Supported}]")}");
        
        return regex.IsMatch(instruction);
    }
}