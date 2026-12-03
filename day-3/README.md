# Day 3 — Foggy Forest

## Problem

A forest is mapped as a grid of characters, where `#` is a tree and `.` is
open ground:

```
#..#
.##.
.##.
#..#
```

The puzzle input is the map of the forest
(`FoggyForest/Resources/input.txt`, 141 columns × 140 rows, 1,690 trees).

## Solution

The solution is a .NET 11 console application (`FoggyForest`) with a unit
test project (`ForestForest.UnitTests`).

```
day-3/
├── FoggyForest/
│   ├── Program.cs                   # Entry point: reads the input, prints the answer
│   ├── Entities/Coordinates.cs      # A grid position, and the other corners of a square from it
│   ├── Entities/Tree.cs             # A tree and its position
│   ├── Entities/Forest.cs           # The grid size and its trees
│   ├── IO/ForestReader.cs           # Reads the map from the input stream
│   ├── Services/SquaresFinder.cs    # Counts the squares formed by trees
│   └── Resources/input.txt          # Puzzle input, embedded in the assembly
└── ForestForest.UnitTests/
    └── Services/SquaresFinderTests.cs
```

The solution starts with these steps:

1. **Load the input.** `input.txt` is compiled into the assembly as an
   embedded resource. `Program.cs` opens it with
   `Assembly.GetManifestResourceStream`, so the program needs no file path at
   run time.
2. **Read.** `ForestReader.GetForestAsync` reads the stream line by line. The
   width is the length of the first line and the height is the number of
   lines. Each `#` becomes a `Tree` at its `(x, y)` position, with `(0, 0)`
   at the top-left corner and `y` growing downwards.

## Part 1 — Count the squares

### Problem

Find the **number of squares** whose four corners are all trees. A square's
sides are parallel to the edges of the grid, and it can be any size from
1 × 1 up to the size of the grid.

### Example

In the map above, two squares have a tree at each corner:

| Top-left corner | Size | Corners |
|-----------------|------|---------|
| (0, 0) | 3 | (0, 0), (3, 0), (3, 3), (0, 3) |
| (1, 1) | 1 | (1, 1), (2, 1), (2, 2), (1, 2) |

The answer is `2`.

### How it works

`SquaresFinder.Count` treats each tree as the possible top-left corner of a
square. For each size, starting at 1, it uses `Coordinates` to find the
top-right, bottom-right, and bottom-left corners:

1. If any corner is outside the forest (`Forest.IsIn`), no larger square can
   fit either, so it moves on to the next tree.
2. If all three corners are trees (`Forest.IsTreeAt`), it counts one square.
3. It then tries the next size.

Each square has exactly one top-left corner, so it is counted exactly once.
`Program.cs` prints the total as a `long`.

For t trees in a grid of side n, this runs in O(t² × n) time: each tree tries
up to n sizes, and `Forest.IsTreeAt` scans the list of trees to check each
corner.

## Running

```bash
# Print the answer
dotnet run --project FoggyForest/FoggyForest.csproj

# Run the unit tests
dotnet test ForestForest.UnitTests/ForestForest.UnitTests.csproj
```
