using Octelys.AdventOfCode.PeacefulParlor.Entities;

namespace Octelys.AdventOfCode.PeacefulParlor.Services;

public static class Printer
{
    public static long Print(Circuit circuit)
    {
        long duration = 0;
        
        for (uint row = 0; row < circuit.Height; row++)
        {
            for (uint column = 0; column < circuit.Width; column++)
            {
                duration += PrintDurations.Compute(circuit, row, column);
            }
        }

        return duration;
    }
}