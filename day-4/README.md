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
│   ├── Entities/Coordinates.cs      # A grid position; subtracting two gives a Vector
│   ├── Entities/Vector.cs           # A displacement between two positions, and its 90° rotation
│   ├── Entities/Tree.cs             # A tree and its position
│   ├── Entities/Forest.cs           # The grid size and its trees
│   ├── IO/ForestReader.cs           # Reads the map from the input stream
│   ├── Services/SquaresFinder.cs    # Counts the squares formed by trees, in any orientation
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

Part 1 was first solved in commit `0706d12`: each tree was treated as the
top-left corner of a square, and every size was tried until a corner fell
outside the grid.

That code has since been replaced by the Part 2 algorithm below. A square
whose sides are parallel to the grid is just a square with no tilt, so the
Part 2 count includes every Part 1 square. `Program.cs` now prints only the
Part 2 answer.

## Part 2 — Count the tilted squares

### Problem

Squares no longer need to be parallel to the edges of the grid. Find the
**number of squares, in any orientation,** whose four corners are all trees.

### Example

In this map, the four trees form a square tilted by 45°:

```
..#..
.....
#...#
.....
..#..
```

| Corner | Position |
|--------|----------|
| Top | (2, 0) |
| Right | (4, 2) |
| Bottom | (2, 4) |
| Left | (0, 2) |

Each side goes 2 across and 2 down (or up), so all four sides have the same
length and meet at right angles. Part 1 finds no square here; Part 2 finds
`1`.

In a 7 × 7 grid filled with trees, Part 1 counts 91 squares, while Part 2
counts 196: the 91 upright ones plus 105 tilted ones.

### How it works

Two trees are enough to define a square: the vector from the first to the
second is one side, and the other two corners follow by turning that side by
90°. `SquaresFinder.Count` uses this for each tree, taken as the first
corner:

1. **Pick the second corner.** It tries every grid position `(x, y)` with
   `x` greater than the first corner's `x`, and `y` greater than or equal to
   its `y`. Positions without a tree are skipped.
2. **Get the side.** Subtracting the two `Coordinates` gives the side as a
   `Vector` `(dx, dy)`.
3. **Find the third corner.** `Vector.Rotate90Degrees` turns the side into
   `(-dy, dx)`, a quarter turn clockwise on screen, since `y` grows
   downwards. Adding it to the second corner gives the third corner.
4. **Find the fourth corner.** Turning the side again gives `(-dx, -dy)`.
   Adding it to the third corner gives the fourth corner.
5. **Count it.** If the third and fourth corners are both trees
   (`Forest.IsTreeAt`), it counts one square. A corner outside the grid is
   never a tree, so no separate bounds check is needed.

For the example above, the first corner is `(2, 0)` and the second is
`(4, 2)`. The side is `(2, 2)`; turned, it is `(-2, 2)`, which gives
`(2, 4)`; turned again, it is `(-2, -2)`, which gives `(0, 2)`.

#### Why each square is counted once

Going around a square, its four sides are `v`, `v` turned once, twice and
three times. Exactly one of these four vectors has `dx > 0` and `dy ≥ 0`,
and step 1 only accepts that one. So each square is found from exactly one
starting corner and one second corner. An upright square is found through
its top side, with `dy = 0`, which is how the Part 1 squares are included.

#### Performance

The work is spread over threads with `Parallel.ForEach` over the trees, and
nested `Parallel.For` loops over `x` and `y`. The count is updated with
`Interlocked.Increment`, and a progress line shows which tree is being
processed.

For t trees in a grid of side n, this runs in O(t² × n²) time: each tree
tries up to n² positions for the second corner, and `Forest.IsTreeAt` scans
the list of trees to check each corner.

## Running

```bash
# Print the answer
dotnet run --project FoggyForest/FoggyForest.csproj

# Run the unit tests
dotnet test ForestForest.UnitTests/ForestForest.UnitTests.csproj
```
