# Day 1 — Dusty Shed

## Problem

The puzzle input is a list of container IDs, one positive integer per line
(`DustyShed/Resources/input.txt`, 2,011 lines covering 500 distinct IDs). The
same ID can appear many times.

The puzzle asks for two answers:

1. **Most common containers**: find the 3 IDs that appear most often, and
   multiply them together.
2. **Least common containers**: find the 3 IDs that appear least often, and
   multiply them together.

### Example

```
57, 57, 55, 57, 76, 78, 57, 45, 43, 78, 43, 76, 43, 78, 57, 45, 57, 76, 43, 43, 76
```

| ID | Occurrences |
|----|-------------|
| 57 | 6 |
| 43 | 5 |
| 76 | 4 |
| 78 | 3 |
| 45 | 2 |
| 55 | 1 |

- The most common IDs are `76, 57, 43`, so the first answer is `76 × 57 × 43 = 186,276`.
- The least common IDs are `78, 55, 45`, so the second answer is `78 × 55 × 45 = 193,050`.

## Solution

The solution is a .NET 11 console application (`DustyShed`) with a unit test
project (`DustyShed.UnitTests`).

```
day-1/
├── DustyShed/
│   ├── Program.cs                  # Entry point: reads the input, prints both answers
│   ├── IO/ContainerListReader.cs   # Parses the input stream into a list of IDs
│   ├── Services/DetectionService.cs# Finds the most and least common IDs
│   └── Resources/input.txt         # Puzzle input, embedded in the assembly
└── DustyShed.UnitTests/
    └── Services/DetectionServiceTests.cs
```

### How it works

1. **Load the input.** `input.txt` is compiled into the assembly as an
   embedded resource. `Program.cs` opens it with
   `Assembly.GetManifestResourceStream`, so the program needs no file path at
   run time.
2. **Parse.** `ContainerListReader.GetContainersAsync` reads the stream line by
   line and parses each line as a `long`. It skips lines that aren't numbers,
   such as blank lines.
3. **Count and rank.** `DetectionService` groups the IDs and counts how often
   each one occurs:
   - `FindMostCommonContainers` sorts the groups by count, highest first, and
     keeps the top 3.
   - `FindLeastCommonContainers` sorts the groups by count, lowest first, and
     keeps the top 3.

   Both methods return the 3 IDs sorted from largest to smallest ID.
4. **Combine.** `Program.cs` multiplies the 3 IDs of each list, using a `long`
   to avoid overflow, and prints both products.

The solution runs in O(n log n) time: grouping is linear and sorting the
distinct IDs is O(k log k), where k ≤ n.

### Ties

If several IDs share the same count at the cut-off position, the result
depends on input order: LINQ's `OrderBy` is a stable sort, so the ID that
appears first in the input wins. The provided input has no such ties: the 3
most common IDs occur 7, 6 and 6 times, and the 3 least common occur 1, 1 and
2 times, while every other ID occurs 3 to 5 times.

## Running

```bash
# Print both answers
dotnet run --project DustyShed/DustyShed.csproj

# Run the unit tests
dotnet test DustyShed.UnitTests/DustyShed.UnitTests.csproj
```
