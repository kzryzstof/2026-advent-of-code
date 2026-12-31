# Day 9 — Peaceful Parlor

## Problem

A circuit board is printed as a grid of tiles, and part of it has been
damaged. Each tile is one of:

| Tile | Meaning |
|------|---------|
| `\|` | Vertical trace, connecting above and below. |
| `-` | Horizontal trace, connecting left and right. |
| `F` | Corner connecting below and right. |
| `7` | Corner connecting below and left. |
| `L` | Corner connecting above and right. |
| `J` | Corner connecting above and left. |
| `#` | Obstruction: nothing can be printed there. |
| `.` | Damaged tile: its trace is missing and has to be worked out. |

For example:

```
...#..
......
F...F.
L..7..
......
...#..
```

The puzzle input (`PeacefulParlor/Resources/input.txt`) is a grid of 140
rows of 140 tiles, 13,262 of which are damaged and 606 of which are
obstructions.

## Solution

The solution is a .NET 11 console application (`PeacefulParlor`) with a
unit test project (`PeacefulParlor.UnitTests`).

```
day-9/
├── PeacefulParlor/
│   ├── Program.cs                    # Entry point: reads the circuit, repairs it, prints the print duration
│   ├── Entities/Circuit.cs           # The grid of tiles, indexed by row and column
│   ├── Entities/Tiles.cs             # The characters used for each kind of tile
│   ├── Entities/PrintDurations.cs    # The time it takes to print one tile
│   ├── IO/CircuitReader.cs           # Reads the input into a circuit
│   ├── Services/CircuitRepairer.cs   # Replaces damaged tiles until nothing more can be deduced
│   ├── Services/TileDeducer.cs       # Deduces a damaged tile from the tiles around it
│   ├── Services/TraceDeducer.cs      # Deduces a straight trace between two facing corners
│   ├── Services/Printer.cs           # Adds up the print duration of every tile
│   └── Resources/input.txt           # Puzzle input, embedded in the assembly
└── PeacefulParlor.UnitTests/
    ├── IO/CircuitReaderTests.cs
    ├── Services/TileDeducerTests.cs
    ├── Services/CircuitRepairerTests.cs
    └── Services/PrinterTests.cs
```

The solution starts with these steps:

1. **Load the input.** `input.txt` is compiled into the assembly as an
   embedded resource. `Program.cs` opens it with
   `Assembly.GetManifestResourceStream`, so the program needs no file path at
   run time.
2. **Read.** `CircuitReader.ReadAsync` reads the input line by line and
   turns each line into a row of characters, stopping at the first empty
   line. The rows make up a `Circuit`.

## Part 1 — Print duration

### Problem

Repair the damaged tiles, then work out how long the repaired circuit takes
to print. Each tile has a base duration, multiplied by a factor that grows
with its position:

| Tile | Base duration |
|------|---------------|
| `\|` | 2 |
| `-` | 3 |
| `F` | 5 |
| `7` | 7 |
| `L` | 11 |
| `J` | 13 |

The factor of the tile at row `r` and column `c` (both starting at 0) is
`1 + r + 1000·c`. Obstructions and tiles that are still damaged take no
time. The answer is the sum over every tile.

### Example

The 3×3 circuit

```
...
.#.
...
```

is repaired into a loop around the obstruction:

```
F-7
|#|
L-J
```

which takes

| Tile | Position | Duration |
|------|----------|----------|
| `F` | 0,0 | 5 × 1 = 5 |
| `-` | 0,1 | 3 × 1,001 = 3,003 |
| `7` | 0,2 | 7 × 2,001 = 14,007 |
| `\|` | 1,0 | 2 × 2 = 4 |
| `\|` | 1,2 | 2 × 2,002 = 4,004 |
| `L` | 2,0 | 11 × 3 = 33 |
| `-` | 2,1 | 3 × 1,003 = 3,009 |
| `J` | 2,2 | 13 × 2,003 = 26,039 |

for a total of **50,104** milliseconds.

The 6×6 example above is repaired into

```
F-7#F7
L.....
F..JF.
L..7..
F.....
L-J#LJ
```

and takes **290,521** milliseconds. Some tiles stay damaged: nothing around
them is enough to tell what they should be.

### How it works

`CircuitRepairer.Repair` goes over the whole grid in two passes, and
repeats both until neither replaces a tile:

1. **Deduce tiles.** For every damaged tile, `TileDeducer.TryDeduceTile`
   tries, in this order:
   - **Grid corners.** A damaged tile in one of the four corners of the grid
     can only turn inwards: `F` top left, `7` top right, `L` bottom left
     and `J` bottom right.
   - **Undamaged neighbours.** A neighbour *connects* when it has a trace
     pointing at the tile: `|`, `F` or `7` above, `|`, `L` or `J` below, `-`,
     `F` or `L` on the left, and `-`, `7` or `J` on the right. If at least
     two undamaged neighbours connect, the tile becomes the piece that joins
     two of them. When more than two connect, the first pair in the order
     above-left (`J`), above-below (`|`), above-right (`L`), right-below
     (`F`), right-left (`-`), below-left (`7`) wins.
   - **Damaged neighbours.** Otherwise, a damaged neighbour counts as one
     that could connect too. If exactly two neighbours, damaged or not,
     could connect, the tile becomes the piece that joins them. With more
     than two, the tile is left damaged for now.
2. **Deduce traces.** For every damaged tile that is not a grid corner,
   `TraceDeducer.TryDeduceTrace` looks for two corners facing each other
   across it:
   - an `F` or `7` above and an `L` or `J` below make it a `|`;
   - an `F` or `L` on the left and a `7` or `J` on the right make it a `-`.

Each repaired tile can give its neighbours enough information to be
repaired in turn, which is why the passes repeat. The grid is updated in
place, so a tile repaired early in a pass is already visible to the tiles
after it in the same pass.

Once the circuit is repaired, `Printer.Print` adds up
`PrintDurations.Compute` for every tile, and `Program.cs` prints the total:
**`7975420938`** milliseconds for the puzzle input.

#### Performance

Each pass looks at every tile once and checks at most its four
neighbours, about 19,600 tiles for the puzzle input. The number of passes
depends on how far the repairs spread, and the whole program runs in well
under a second.

## Running

```bash
# Print the print duration of the repaired circuit
dotnet run --project PeacefulParlor/PeacefulParlor.csproj

# Run the unit tests
dotnet test PeacefulParlor.UnitTests/PeacefulParlor.UnitTests.csproj
```
