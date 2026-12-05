using Octelys.AdventOfCode.PerilousPier.Entities;

namespace Octelys.AdventOfCode.PerilousPier.Services;

public static class WildcardExpander
{
    public static IEnumerable<string> EnumerateVariants(string originalInstruction)
    {
        Dictionary<int, int> wildcardIndexes = FindWildcardIndexes(originalInstruction);

        if (!wildcardIndexes.Any())
        {
            yield return originalInstruction;
            yield break;
        }
        
        foreach (Dictionary<int, char> replacedWildcard in GetReplacedWildcard(wildcardIndexes))
        {
            string newInstruction = string.Empty;
            
            for (var instructionIndex = 0; instructionIndex < originalInstruction.Length; instructionIndex++)
            {
                //  Finds out if the current character is a wildcard character.
                //  If it is not, it will just add the current character to the new instruction.
                if (!replacedWildcard.TryGetValue(instructionIndex, out var wildcardColor))
                {
                    newInstruction += originalInstruction[instructionIndex];
                }
                else
                {
                    newInstruction += wildcardColor;
                }
            }

            yield return newInstruction;
        }
    }

    private static IEnumerable<Dictionary<int, char>> GetReplacedWildcard(Dictionary<int, int> wildcardIndexes)
    {
        while(wildcardIndexes.Any(color => color.Value + 1 < Colors.Supported.Length))
        {
            bool isLooped = true;
            
            Dictionary<int, char> replacedWildcard = new();

            var copy = new Dictionary<int, int>(wildcardIndexes);

            foreach (var (index, previousColorIndex) in copy)
            {
                var colorIndex = previousColorIndex;

                if (isLooped)
                {
                    colorIndex = previousColorIndex + 1;

                    if (colorIndex >= Colors.Supported.Length)
                    {
                        colorIndex = 0;
                        isLooped = true;
                    }
                    else
                    {
                        isLooped = false;
                    }
                }

                wildcardIndexes[index] = colorIndex;

                replacedWildcard.Add(index, Colors.Supported[colorIndex]);
            }

            yield return replacedWildcard;
        } 
    }
    
    private static Dictionary<int, int> FindWildcardIndexes(string instructions)
    {
        Dictionary<int, int> wildcardIndexes = new ();
        
        for(var index = 0; index < instructions.Length; index++)
        {
            if (instructions[index] == Colors.Wildcard)
            {
                wildcardIndexes.Add(index, wildcardIndexes.Count == 0 ? -1 : 0);
            }
        }

        return wildcardIndexes;
    }
}