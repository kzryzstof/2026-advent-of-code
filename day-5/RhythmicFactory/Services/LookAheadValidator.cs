using Octelys.AdventOfCode.RhythmicFactory.Entities;

namespace Octelys.AdventOfCode.RhythmicFactory.Services;

public static class LookAheadValidator
{
    public static bool IsValid(string expectedBarcode, int instructionsLength, string instructions)
    {
        var lookAheadInstructions = expectedBarcode[instructionsLength..];

        for (var instructionIndex = 0; instructionIndex < instructions.Length; instructionIndex++)
        {
            if (instructionIndex >= lookAheadInstructions.Length)
            {
                return true;
            }

            var color = instructions[instructionIndex];
            
            if (color == Colors.Wildcard)
            {
                continue;
            }

            var lookAheadColor = lookAheadInstructions[instructionIndex];
            
            if (lookAheadColor == Colors.Wildcard)
            {
                continue;
            }

            if (color != lookAheadColor)
            {
                return false;
            }
        }

        return true;
    }
}