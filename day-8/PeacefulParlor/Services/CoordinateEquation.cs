using System.Numerics;
using Octelys.AdventOfCode.PeacefulParlor.Entities;

namespace Octelys.AdventOfCode.PeacefulParlor.Services;

internal sealed class CoordinateEquation
{
    private readonly Dictionary<LocationId, BigInteger> _terms = [];
    private BigInteger _x;
    private BigInteger _y;

    public static void Resolve(Instructions instructions, IEnumerable<IInstruction> rules)
    {
        var locations = instructions.ByLocationId;
        var pivots = new Dictionary<LocationId, CoordinateEquation>();

        foreach (IInstruction rule in rules)
        {
            var row = new CoordinateEquation();

            // An offset gives A - B = offset. A midpoint gives 2A - B - C = 0.
            if (rule is OffsetFromInstruction offset)
            {
                row._x = offset.Offset.X;
                row._y = offset.Offset.Y;
            }

            row.Add(locations[rule.LocationId], rule is BetweenInstruction ? 2 : 1);

            foreach (var id in rule.Requires)
            {
                row.Add(locations[id], -1);
            }

            foreach (var (id, pivot) in pivots)
            {
                row.Eliminate(id, pivot);
            }

            if (row._terms.Count == 0)
            {
                if (!row._x.IsZero || !row._y.IsZero)
                {
                    throw new InvalidDataException($"Conflicting coordinates at line {rule.LineNumber}.");
                }

                continue;
            }

            var key = row._terms.Keys.First();

            foreach (var pivot in pivots.Values)
            {
                pivot.Eliminate(key, row);
            }

            pivots.Add(key, row);
        }

        foreach ((LocationId id, CoordinateEquation row) in pivots)
        {
            // Any remaining non-pivot term is a free variable.
            if (row._terms.Count != 1)
            {
                continue;
            }

            BigInteger divisor = row._terms[id];

            if (row._x % divisor != 0 || row._y % divisor != 0)
            {
                throw new InvalidDataException($"Non-integral coordinates for {id}.");
            }

            var newKnownInstruction = new KnownInstruction(
                0,
                id,
                (long)(row._x / divisor),
                (long)(row._y / divisor));
            
            locations[id].Add(newKnownInstruction, instructions);
        }
    }

    private void Add(Location location, int coefficient)
    {
        if (location.IsKnown)
        {
            _x -= (BigInteger)coefficient * location.KnownInstruction.X;
            _y -= (BigInteger)coefficient * location.KnownInstruction.Y;
            return;
        }

        Set(location.LocationId, _terms.GetValueOrDefault(location.LocationId) + coefficient);
    }

    private void Set(LocationId id, BigInteger value)
    {
        if (value.IsZero)
        {
            _terms.Remove(id);
        }
        else
        {
            _terms[id] = value;
        }
    }

    private void Eliminate(LocationId id, CoordinateEquation pivot)
    {
        if (!_terms.TryGetValue(id, out var coefficient))
        {
            return;
        }

        BigInteger divisor = BigInteger.GreatestCommonDivisor(coefficient, pivot._terms[id]);
        BigInteger scale = pivot._terms[id] / divisor;
        BigInteger factor = coefficient / divisor;

        foreach (var key in _terms.Keys.Union(pivot._terms.Keys).ToArray())
        {
            Set(key, scale * _terms.GetValueOrDefault(key) - factor * pivot._terms.GetValueOrDefault(key));
        }

        _x = scale * _x - factor * pivot._x;
        _y = scale * _y - factor * pivot._y;
    }
}
