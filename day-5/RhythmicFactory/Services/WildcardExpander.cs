using System.Text;
using Octelys.AdventOfCode.RhythmicFactory.Entities;

namespace Octelys.AdventOfCode.RhythmicFactory.Services;

public static class WildcardExpander
{
    public static IEnumerable<string> EnumerateVariants(string barcode, string originalInstruction)
    {
        var wildcardIndexes = FindWildcardIndexes(originalInstruction);

        if (wildcardIndexes.Count == 0)
        {
            yield return originalInstruction;
            yield break;
        }
        
        foreach (var replacedWildcard in GetReplacedWildcards(
                     barcode,
                     originalInstruction.Length,
                     wildcardIndexes))
        {
            StringBuilder newInstruction = new ();
            
            for (var instructionIndex = 0; instructionIndex < originalInstruction.Length; instructionIndex++)
            {
                //  Finds out if the current character is a wildcard character.
                //  If it is not, it will just add the current character to the new instruction.
                if (!replacedWildcard.TryGetValue(instructionIndex, out var wildcardColor))
                {
                    newInstruction.Append(originalInstruction[instructionIndex]);
                }
                else
                {
                    newInstruction.Append(wildcardColor);
                }
            }

            yield return newInstruction.ToString();
        }
    }

    private static IEnumerable<Dictionary<int, char>> FindNextWildcardReplacement(
        string expectedBarcode,
        int instructionsLength,
        Dictionary<int, char> replacedWildcards,
        List<WildcardState> wildcardStates,
        int wildcardIndex)
    
    {
        if (wildcardIndex >= wildcardStates.Count)
        {
            //  End of the recursion.
            yield return replacedWildcards;
            yield break;
        }

        WildcardState wildcardState = wildcardStates[wildcardIndex];

        while (true)
        {
            var colorIndex = wildcardState.ColorIndex + 1;

            //  Reset the other wildcards.
            for (var otherWildcardIndex = wildcardIndex + 1;
                 otherWildcardIndex < wildcardStates.Count;
                 otherWildcardIndex++)
            {
                wildcardStates[otherWildcardIndex].ColorIndex = -1;
            }

            if (colorIndex >= Colors.Supported.Length)
            {
                yield break;
            }

            var newColor = Colors.Supported[colorIndex];

            //  Important short-circuiting here, as we don't want to continue
            //  with this color (and all the downstream combinations)
            //  if it is not compatible with the look-ahead colors.
            if (!IsLookAheadValid(expectedBarcode, instructionsLength, wildcardState, newColor, colorIndex))
            {
                continue;
            }

            //  This color at the position is valid if this instruction is repeated.
            wildcardState.ColorIndex = colorIndex;
            replacedWildcards[wildcardState.InstructionIndex] = Colors.Supported[colorIndex];

            foreach (var replaced in FindNextWildcardReplacement(
                         expectedBarcode,
                         instructionsLength,
                         replacedWildcards,
                         wildcardStates,
                         wildcardIndex + 1))
            {
                yield return replaced;
            }
        }
    }

    private static bool IsLookAheadValid(
        string expectedBarcode,
        int instructionsLength,
        WildcardState wildcardState,
        char newColor,
        int colorIndex)
    {
        var instructionRepeatCount = 1;
            
        //  Do an immediate check ahead if this is potentially valid.
        bool isValid = true;

        while (isValid && (instructionRepeatCount * instructionsLength) + wildcardState.InstructionIndex <
               expectedBarcode.Length)
        {
            var lookAheadColor =
                expectedBarcode[(instructionRepeatCount * instructionsLength) + wildcardState.InstructionIndex];

            if (lookAheadColor != Colors.Wildcard && lookAheadColor != newColor)
            {
                //  No need to continue with this color, as it is not compatible with the look-ahead color.
                wildcardState.ColorIndex = colorIndex;
                isValid = false;
                continue;
            }

            instructionRepeatCount++;
        }

        return isValid;
    }

    private static IEnumerable<Dictionary<int, char>> GetReplacedWildcards(
        string expectedBarcode,
        int instructionsLength,
        Dictionary<int, int> wildcardIndexes)
    {
        //  Builds the state of wildcards which will be passed to the
        //  recursive function to find the next replacement.
        var wildcardStates = wildcardIndexes
            .Select(color => new WildcardState
            {
                InstructionIndex = color.Key,
                ColorIndex = color.Value
            }).OrderBy(state => state.InstructionIndex)
            .ToList();

        Dictionary<int, char> replacedWildcard = new();
        
        foreach(var replaced in  FindNextWildcardReplacement(
                expectedBarcode,
                instructionsLength,
                replacedWildcard,
                wildcardStates,
                0))
        {
            yield return replaced;
            
        }
    }
    
    private static Dictionary<int, int> FindWildcardIndexes(string instructions)
    {
        Dictionary<int, int> wildcardIndexes = new ();
        
        for(var index = 0; index < instructions.Length; index++)
        {
            if (instructions[index] == Colors.Wildcard)
            {
                wildcardIndexes.Add(index, -1);
            }
        }

        return wildcardIndexes;
    }
}