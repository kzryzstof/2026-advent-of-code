using Octelys.AdventOfCode.PeacefulParlor.Entities;

namespace Octelys.AdventOfCode.PeacefulParlor.Services;

public static class BarrelOfQuantumUncertaintyLocator
{
    public static KnownInstruction? Locate(Instructions instructions)
    {
        var locations = instructions.ByLocationId;

        var unknownLocations = locations
            .Values
            .SelectMany(location => location.Instructions)
            .Where(i => i is not KnownInstruction)
            .ToArray();

        bool changed;

        do
        {
            changed = false;

            foreach (IInstruction instruction in unknownLocations)
            {
                Location location = locations[instruction.LocationId];

                if (!location.IsKnown)
                {
                    if (instruction.Requires.All(id => locations[id].IsKnown) &&
                        instruction.Resolve(instructions) is KnownInstruction knownInstruction)
                    {
                        location.Add(knownInstruction, instructions);
                        changed = true;
                    }

                    continue;
                }

                KnownInstruction known = location.KnownInstruction;

                if (instruction is OffsetFromInstruction offset)
                {
                    Location fromLocation = locations[offset.FromLocationId];

                    if (!fromLocation.IsKnown)
                    {
                        var knownCoordinates = new KnownInstruction(
                            instruction.LineNumber,
                            fromLocation.LocationId,
                            known.X - offset.Offset.X,
                            known.Y - offset.Offset.Y);
                        
                        fromLocation.Add(knownCoordinates, instructions);
                        changed = true;
                    }
                }
                else if (instruction is BetweenInstruction between)
                {
                    var fromLocation = locations[between.FromLocationId];
                    var toLocation = locations[between.ToLocationId];

                    if (fromLocation.IsKnown == toLocation.IsKnown)
                    {
                        continue;
                    }

                    KnownInstruction knownToLocation = (fromLocation.IsKnown ? fromLocation : toLocation).KnownInstruction;
                    
                    Location unknownLocation = fromLocation.IsKnown ? toLocation : fromLocation;

                    var deducedLocation = new KnownInstruction(
                        instruction.LineNumber,
                        unknownLocation.LocationId,
                        2 * known.X - knownToLocation.X,
                        2 * known.Y - knownToLocation.Y);
                    
                    unknownLocation.Add(deducedLocation, instructions);
                    changed = true;
                }
            }
        } while (changed);

        if (locations.TryGetValue(Constants.BarrelOfQuantumUncertainty, out Location? targetBarrel) && !targetBarrel.IsKnown)
        {
            CoordinateEquation.Resolve(instructions, unknownLocations);
        }

        Console.WriteLine($"Known locations: {locations.Values.Count(location => location.IsKnown)}");

        return locations.TryGetValue(Constants.BarrelOfQuantumUncertainty, out var barrel) && barrel.IsKnown
            ? barrel.KnownInstruction
            : null;
    }
}
