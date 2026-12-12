# Day 7 — Lava Flows

## Problem

The emergency backup shovel is buried somewhere near a volcano, and the
instructions to find it describe a set of 2D locations. Each location is
named by a unique sequence of capital letters and is given in one of three
ways:

| Instruction | Meaning |
|-------------|---------|
| `X is at 123,456` | `X` is at coordinates `123,456`. |
| `Y is -2,+8 from X` | `Y` is `-2,+8` away from `X` (at `121,464` if `X` is at `123,456`). |
| `Z is between X and Y` | `Z` is exactly halfway between `X` and `Y` (at `122,460` with the two above). |

For example:

```
A is at 10606,13707
B is +17,-161 from A
C is -91,+60 from D
E is at 10379,13888
G is +0,-0 from H
SHOVEL is between F and C
F is at 9960,13817
D is between E and B
```

The instructions come in no particular order: a location can be described
from another one that only appears further down. Many of them are also
unrelated to the shovel, like `G` above.

The puzzle input (`LavaFlows/Resources/input.txt`) has 801 instructions:
115 known coordinates, 338 offsets and 348 midpoints. Some names are
described more than once, so the 801 lines cover 614 locations.

## Solution

The solution is a .NET 11 console application (`LavaFlows`) with a unit
test project (`LavaFlows.UnitTests`).

```
day-7/
├── LavaFlows/
│   ├── Program.cs                         # Entry point: reads the instructions, prints where the shovel is
│   ├── Entities/Location.cs               # A named location and every description of its coordinates
│   ├── Entities/ICoordinates.cs           # A description of where a location is
│   ├── Entities/KnownCoordinates.cs       # "X is at 123,456"
│   ├── Entities/OffsetFromCoordinates.cs  # "Y is -2,+8 from X"
│   ├── Entities/BetweenCoordinates.cs     # "Z is between X and Y"
│   ├── Entities/Offset.cs                 # A (X, Y) offset
│   ├── Entities/Instructions.cs           # All the locations, keyed by name
│   ├── Entities/Constants.cs              # The name of the SHOVEL location
│   ├── IO/InstructionsReader.cs           # Reads the input into locations
│   ├── Services/UnusedLocationDetector.cs # Finds the locations nothing else refers to
│   ├── Services/ShovelLocator.cs          # Works out the coordinates of the SHOVEL
│   └── Resources/input.txt                # Puzzle input, embedded in the assembly
└── LavaFlows.UnitTests/
    ├── IO/InstructionsReaderTests.cs
    ├── Services/UnusedLocationDetectorTests.cs
    └── Services/ShovelLocatorTests.cs
```

The solution starts with these steps:

1. **Load the input.** `input.txt` is compiled into the assembly as an
   embedded resource. `Program.cs` opens it with
   `Assembly.GetManifestResourceStream`, so the program needs no file path at
   run time.
2. **Read.** `InstructionsReader.ReadAsync` reads the input line by line and
   matches each line against three regular expressions, one per kind of
   instruction. Each match becomes an `ICoordinates`: a `KnownCoordinates`,
   an `OffsetFromCoordinates` or a `BetweenCoordinates`. The first time a
   name appears, a `Location` is created for it; when the same name shows
   up again, the new description is added to the existing `Location`, which
   keeps them all. A line that matches none of the patterns stops the
   program with an error.

## Part 1 — The shovel

### Problem

Follow the instructions as necessary and give the coordinates of the
**`SHOVEL`**.

### Example

With the instructions above:

1. `SHOVEL` is between `F` (`9960,13817`) and `C`, which is unknown.
2. `C` is `-91,+60` from `D`, which is unknown.
3. `D` is between `E` (`10379,13888`) and `B`, which is unknown.
4. `B` is `+17,-161` from `A` (`10606,13707`), so `B` is at `10623,13546`.
5. `D` is halfway between `E` and `B`, at `10501,13717`.
6. `C` is `-91,+60` from `D`, at `10410,13777`.
7. `SHOVEL` is halfway between `F` and `C`, at **`10185,13797`**.

`G` plays no part in this, and neither does `H`, which is never described.

### How it works

The instructions form a dependency graph: each offset depends on one
location and each midpoint on two. The solution starts at the `SHOVEL` and
works backwards, resolving only the locations it actually needs:

1. **Drop the unrelated locations.** `UnusedLocationDetector` lists every
   location (other than the `SHOVEL`) that no other instruction refers to,
   and `Program.cs` builds a new `Instructions` without them. In the
   example, that is `G`.
2. **Start at the shovel.** `ShovelLocator.Locate` looks up the `SHOVEL`
   location and asks it to resolve itself.
3. **Resolve recursively.** `Location.Resolve` returns its known
   coordinates straight away if it has any. Otherwise it resolves its first
   description:
   - an **offset** resolves the location it starts from, then adds the
     offset;
   - a **midpoint** resolves both locations, then moves halfway from the
     first one to the second. Halving an odd distance truncates towards
     zero, so the midpoint ends up on the side of the first location.
4. **Remember the result.** Once a location is resolved, its
   `KnownCoordinates` are added to its descriptions, so a location used by
   several others is only worked out once.

`Program.cs` prints the coordinates of the `SHOVEL`.

#### Performance

Resolving the shovel visits each location it depends on once, thanks to
the stored results. Most of the time goes into
`UnusedLocationDetector`, which checks every location against every other
one: about 377,000 checks for the 614 locations, which takes well under a
second. In the puzzle input, 178 locations are unused.

## Running

```bash
# Print where the shovel is
dotnet run --project LavaFlows/LavaFlows.csproj

# Run the unit tests
dotnet test LavaFlows.UnitTests/LavaFlows.UnitTests.csproj
```
