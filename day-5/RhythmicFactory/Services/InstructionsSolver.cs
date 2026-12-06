using Octelys.AdventOfCode.RhythmicFactory.Entities;

namespace Octelys.AdventOfCode.RhythmicFactory.Services;

public static class InstructionsSolver
{
    public static string Solve(string expectedBarcode)
    {
        if (expectedBarcode.All(color => color == Colors.Wildcard))
        {
            //  If all the colors are wildcards,
            //  we can just return a single color as the instruction.
            return Colors.Supported[0].ToString();
        }
        
        //  The minimum length of the instruction is the number of distinct colors in the barcode.
        var minimumInstructionsLength = GetMinimumInstructionsLength(expectedBarcode);
        
        var loopNumber = 0;

        //  Starts with the minimum length of the instruction and increases it until it finds a valid instruction.
        for(var instructionsLength = minimumInstructionsLength; instructionsLength <= expectedBarcode.Length; instructionsLength++)
        {
            var i = Interlocked.Increment(ref loopNumber);
            Console.Write($"Trying instructions length: {i:N0} (max={expectedBarcode.Length})                           \r");
            
            var instructions = expectedBarcode[..instructionsLength];

            if (!LookAheadValidator.IsValid(expectedBarcode, instructionsLength, instructions))
            {
                continue;
            }

            foreach(var replacedInstructions in WildcardExpander.EnumerateVariants(expectedBarcode, instructions)) 
            {
                if (ProducesBarcodeWhenRepeated(expectedBarcode, replacedInstructions))
                {
                    return replacedInstructions;
                }
            };
        }

        throw new Exception("No valid instruction found");
    }

    private static int GetMinimumInstructionsLength(string expectedBarcode)
    {
        return expectedBarcode.Contains(Colors.Wildcard) ? 
            expectedBarcode.Where(color => color != Colors.Wildcard)
                .Distinct().Count() : 1;
    }

    private static bool ProducesBarcodeWhenRepeated(string expectedBarcode, string instruction)
    {
        var currentIndex = 0;
        
        do
        {
            if (!BarcodeMatcher.IsCompatible(expectedBarcode, currentIndex, instruction))
            {
                return false;
            }

            currentIndex += instruction.Length;
                
        } while (currentIndex < expectedBarcode.Length);

        return true;
    }
}