# Day 6 — Obscured Airfield

## Problem

The airfield's lights are laid out in a square grid and wired to their
neighbours: up, down, left and right. The input lists the wires, one light
per line, as the light's ID, a `-`, and the comma-separated IDs of some of
the lights it is wired to:

```
7-8
6-9,8
1-4,6
5-7,6,2
9-2,4
3-1
8-3
```

Each wire is listed only once, on one of its two lights, and the lines are
in no particular order. Put back together, these seven lines describe a
3×3 grid:

```
4--1--3
|  |  |
9--6--8
|  |  |
2--5--7
```

The puzzle input (`ObscuredAirfield/Resources/input.txt`) has 1,558 lines
describing 1,681 lights, a 41×41 grid.

## Solution

The solution is a .NET 11 console application (`ObscuredAirfield`) with a
unit test project (`ObscuredAirfield.UnitTests`).

```
day-6/
├── ObscuredAirfield/
│   ├── Program.cs                  # Entry point: reads the lights, prints the center light's ID
│   ├── Entities/Light.cs           # A light, its wires to other lights, and its depth
│   ├── Entities/Constants.cs       # The depth of a light not yet reached
│   ├── IO/LightsReader.cs          # Reads the input into lights wired to each other
│   ├── Services/DepthAssigner.cs   # Numbers the rings of lights from the border inwards
│   ├── Services/CenterFinder.cs    # Returns the deepest light
│   └── Resources/input.txt         # Puzzle input, embedded in the assembly
└── ObscuredAirfield.UnitTests/
    ├── IO/LightsReaderTests.cs
    └── Services/CenterFinderTests.cs
```

The solution starts with these steps:

1. **Load the input.** `input.txt` is compiled into the assembly as an
   embedded resource. `Program.cs` opens it with
   `Assembly.GetManifestResourceStream`, so the program needs no file path at
   run time.
2. **Read.** `LightsReader.ReadAsync` reads the input line by line and
   builds a dictionary of `Light` objects keyed by ID. A light is created
   the first time its ID appears, on either side of the `-`.
   `Light.ConnectTo` adds the wire to both lights, so every light ends up
   knowing all of its neighbours, even when the wire was listed on the other
   light's line.

## Part 1 — The center light

### Problem

Find the light at the **center** of the grid and give its ID.

### Example

In the 3×3 grid above, the center light is **`6`**: it is the only light
wired to four others (`1`, `9`, `8` and `5`).

### How it works

The lines are shuffled and the IDs say nothing about positions, so the
grid can't be read row by row. Instead, `CenterFinder.FindCenter` peels the
grid like an onion, one ring at a time, and returns the light in the last
ring:

1. **Find the border.** A light on the edge of the grid has fewer than four
   neighbours (two in the corners, three along the sides). `Light.IsBorder`
   checks this, and `DepthAssigner.Assign` gives every border light a depth
   of `1`.
2. **Move inwards.** Each round, every light that has no depth yet and is
   wired to a light of the previous depth gets the next depth. Starting from
   the whole border at once, this is a breadth-first search: a light's depth
   is one more than its distance to the closest edge.
3. **Stop when no light is left.** When a round finds no new light, every
   light has a depth.
4. **Pick the deepest light.** In a square grid with an odd side, a single
   light is farthest from every edge. `CenterFinder` returns the light with
   the highest depth.

`Program.cs` prints the ID of that light.

#### Performance

The 41×41 puzzle grid has 21 rings, so the search runs 21 rounds. Each
round scans all 1,681 lights and checks the depths of their neighbours (at
most four), which is about 140,000 checks in all. The whole program runs in
well under a second.

## Running

```bash
# Print the ID of the light at the center of the grid
dotnet run --project ObscuredAirfield/ObscuredAirfield.csproj

# Run the unit tests
dotnet test ObscuredAirfield.UnitTests/ObscuredAirfield.UnitTests.csproj
```
