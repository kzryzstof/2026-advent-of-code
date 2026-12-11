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
│   ├── Program.cs                          # Entry point: reads the lights, prints where light 2026 is
│   ├── Entities/Light.cs                   # A light, its wires, its depth and its coordinates
│   ├── Entities/Coordinates.cs             # An (X, Y) position
│   ├── Entities/Constants.cs               # The depth of a light not yet reached
│   ├── IO/LightsReader.cs                  # Reads the input into lights wired to each other
│   ├── Services/DepthAssigner.cs           # Numbers the rings of lights from the border inwards
│   ├── Services/ObjectCoordinatesMapper.cs # Walks the rings in a spiral to give each light a grid position
│   ├── Services/ObjectToWorldTransform.cs  # Turns, mirrors and shifts the grid onto the known lights
│   └── Resources/input.txt                 # Puzzle input, embedded in the assembly
└── ObscuredAirfield.UnitTests/
    ├── IO/LightsReaderTests.cs
    ├── Services/ObjectCoordinatesMapperTests.cs
    └── Services/ObjectToWorldTransformTests.cs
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
grid can't be read row by row. Instead, `DepthAssigner.Assign` peels the
grid like an onion, one ring at a time, and the center is the light in the
last ring:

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
   light is farthest from every edge, so the light with the highest depth is
   the center.

The depths are also the starting point of Part 2, which now drives
`Program.cs`.

#### Performance

The 41×41 puzzle grid has 21 rings, so the search runs 21 rounds. Each
round scans all 1,681 lights and checks the depths of their neighbours (at
most four), which is about 140,000 checks in all. The whole program runs in
well under a second.

## Part 2 — Light 2026

### Problem

Directly connected lights are all the same distance apart, and the wires
form squares with lights at the corners. But nobody knows which way the grid
should face. To orient it, the lights with IDs `1`, `2` and `3` must go at
these coordinates:

| Light | Coordinates |
|-------|-------------|
| `1` | `47,30` |
| `2` | `29,59` |
| `3` | `56,35` |

After the grid is **flipped and rotated** so those three lights land on
their coordinates, find the coordinates of the light with ID **`2026`**.

### Example

In the 3×3 grid above, if light `1` goes at `11,20`, light `2` at `10,22`
and light `3` at `12,20`, the grid lies as drawn, with light `4` at
`10,20`, and light `7` ends up at **`12,22`**.

### How it works

The wires give the shape of the grid, but not which way up it lies or where
it is. The solution first draws the grid in its own frame, the **object
coordinates**, then finds the move that lays this drawing onto the three
known lights, the **world coordinates**.

1. **Number the rings.** `DepthAssigner.Assign` gives every light its depth,
   as in Part 1.
2. **Draw the grid in a spiral.** `ObjectCoordinatesMapper.Map` starts at a
   corner of the border (a depth-1 light with only two wires) and places it
   at `[0,0]`. It then walks from light to light, always to a neighbour of
   the same depth that has no position yet, and moves one step in the
   current direction each time. At each corner it turns a quarter, cycling
   through down, right, up and left. On the border a corner is a light with
   two wires; on the inner rings it is a light with at most one neighbour
   left to place. When the ring is done, the walk steps onto a neighbour one
   ring deeper and carries on, until every light has a position.
3. **Find the right orientation.** The spiral starts at an arbitrary corner
   and goes in an arbitrary direction, so the drawing may be turned or
   mirrored compared to the airfield. `ObjectToWorldTransform.Transform`
   tries the eight ways a square can lie: four quarter turns
   (`(x, y)` becomes `(y, n − 1 − x)` on an `n × n` grid), then the same four
   turns after swapping `x` and `y`. For each one, `TryAlign` computes the
   shift (world minus object coordinates) of the three known lights. When
   all three need the same shift, the drawing is the right way up.
4. **Shift every light.** `SetWorldCoordinates` adds that shift to each
   light's object coordinates. As a sanity check, `Program.cs` reports any
   two lights that land on the same spot.

`Program.cs` prints the world coordinates of light `2026`.

Three lights are needed: two could match a wrong mirror image if they lie
on the same row, column or diagonal of the grid, but three lights that are
not all on one line fix the orientation.

#### Performance

Drawing the spiral visits each of the 1,681 lights once. Each of the (at
most) eight orientations rewrites all the coordinates, and the duplicate
check compares every light with every other one, about 2.8 million
comparisons. The whole program runs in well under a second.

## Running

```bash
# Print where light 2026 is on the airfield
dotnet run --project ObscuredAirfield/ObscuredAirfield.csproj

# Run the unit tests
dotnet test ObscuredAirfield.UnitTests/ObscuredAirfield.UnitTests.csproj
```
