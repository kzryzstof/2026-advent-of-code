using Octelys.AdventOfCode.PeacefulParlor.Entities;

namespace Octelys.AdventOfCode.PeacefulParlor.Extensions;

public static class InstructionCollectionExtensions
{
    public static IReadOnlyCollection<IInstruction> MergeDuplicates(
        this IReadOnlyCollection<IInstruction> instructions)
    {
        Console.WriteLine($"{instructions.Count} instructions.");
        
        List<IInstruction> uniqueInstructions = [.. instructions];
        int previousCount;
        do
        {
            previousCount = uniqueInstructions.Count;
            for (int i = 0; i < uniqueInstructions.Count; i++)
            {
                for (int j = uniqueInstructions.Count - 1; j > i; j--)
                {
                    var (matched, pair) = uniqueInstructions[i].IsDuplicate(uniqueInstructions[j]);
                    if (!matched || pair is not { } duplicate)
                    {
                        continue;
                    }

                    uniqueInstructions.RemoveAt(j);
                    if (duplicate.Duplicate == duplicate.Original)
                    {
                        continue;
                    }

                    // Apply each alias before comparing more pairs so chains use the current IDs.
                    var removed = duplicate.Duplicate;
                    var kept = duplicate.Original;
                    if (removed == Constants.BarrelOfQuantumUncertainty || removed == Constants.ShovelLocation)
                    {
                        (removed, kept) = (kept, removed);
                    }

                    SubstitutedLocationId[] replacements = [new(removed, kept)];
                    foreach (var instruction in uniqueInstructions)
                    {
                        instruction.Substitute(replacements);
                    }
                }
            }
        } while (uniqueInstructions.Count < previousCount);

        Console.WriteLine($"{uniqueInstructions.Count} unique instructions.");

        return uniqueInstructions;
    }
}