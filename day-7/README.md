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
│   ├── Program.cs                                    # Entry point: reads the instructions, prints where the barrel is
│   ├── Entities/IInstruction.cs                      # One line of the input: a description of where a location is
│   ├── Entities/KnownInstruction.cs                  # "X is at 123,456"
│   ├── Entities/OffsetFromInstruction.cs             # "Y is -2,+8 from X"
│   ├── Entities/BetweenInstruction.cs                # "Z is between X and Y"
│   ├── Entities/Location.cs                          # A named location and every instruction that describes it
│   ├── Entities/LocationId.cs                        # The name of a location (case-insensitive)
│   ├── Entities/Offset.cs                            # A (X, Y) offset
│   ├── Entities/Instructions.cs                      # All the locations, keyed by name
│   ├── Entities/DuplicatedInstructions.cs            # Two instructions that say the same thing
│   ├── Entities/Constants.cs                         # The names of the SHOVEL and of the barrel (X)
│   ├── Extensions/InstructionCollectionExtensions.cs # Merges duplicate instructions and their aliases
│   ├── Extensions/SubstitutedLocationId*.cs          # Renames a location to the alias that is kept
│   ├── IO/InstructionsReader.cs                      # Reads the input into instructions
│   ├── Services/UnusedLocationDetector.cs            # Finds the locations nothing else refers to (Part 1)
│   ├── Services/ShovelLocator.cs                     # Works out the coordinates of the SHOVEL (Part 1)
│   ├── Services/BarrelOfQuantumUncertaintyLocator.cs # Works out the coordinates of X (Part 2)
│   ├── Services/CoordinateEquation.cs                # Solves the remaining instructions as linear equations
│   └── Resources/input.txt                           # Puzzle input, embedded in the assembly
└── LavaFlows.UnitTests/
    ├── IO/InstructionsReaderTests.cs
    ├── Services/UnusedLocationDetectorTests.cs
    ├── Services/ShovelLocatorTests.cs
    └── Services/BarrelOfQuantumUncertaintyLocatorTests.cs
```

The solution starts with these steps:

1. **Load the input.** `input.txt` is compiled into the assembly as an
   embedded resource. `Program.cs` opens it with
   `Assembly.GetManifestResourceStream`, so the program needs no file path at
   run time.
2. **Read.** `InstructionsReader.ReadAsync` reads the input line by line and
   matches each line against three regular expressions, one per kind of
   instruction. Each match becomes an `IInstruction` that remembers its
   line number: a `KnownInstruction`, an `OffsetFromInstruction` or a
   `BetweenInstruction`. A line that matches none of the patterns stops the
   program with an error.
3. **Group by location.** `Instructions` groups the instructions by the
   location they describe, so each `Location` keeps every description of
   itself. A name that is only ever referred to, never described, still
   gets an empty `Location`.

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

> **Note:** the Part 1 code path is currently switched off. `Program.cs`
> only runs Part 2, `ShovelLocator.Locate` and
> `UnusedLocationDetector.DetectUnusedLocations` have their bodies commented
> out, and so do their tests and the `InstructionsReader` tests. The steps
> below describe how Part 1 was solved.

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
   `KnownInstruction` is added to its descriptions, so a location used by
   several others is only worked out once.

`Program.cs` prints the coordinates of the `SHOVEL`.

#### Performance

Resolving the shovel visits each location it depends on once, thanks to
the stored results. Most of the time goes into
`UnusedLocationDetector`, which checks every location against every other
one: about 377,000 checks for the 614 locations, which takes well under a
second. In the puzzle input, 178 locations are unused.

## Part 2 — The barrel of quantum uncertainty

### Problem

Give the coordinates of the **barrel of quantum uncertainty**, the location
named **`X`**. The first line of the input is `X is between HVVBM and QDTF`.

Following the descriptions forwards, as in Part 1, is not enough this time:

- the instructions contain **cycles**, where a location ends up depending
  on itself (`X` is between `B` and `C`, but `B` is described from `X`);
- some locations are described by **more than one** instruction, and two
  instructions can say the same thing under different names, which shows
  that two names are the same place.

The coordinates of a location can therefore also come from reading an
instruction backwards, or from several instructions taken together.

### Example

```
X is between B and C
B is +10,+20 from X
C is at 100,200
```

`X` needs `B`, and `B` needs `X`. Taken together, `B = X + (10,20)` and
`2X = B + C` give `X = C + (10,20)`, so `X` is at **`110,220`** (and `B` at
`120,240`).

On the other hand, a cycle with no known location in it, like

```
X is +10,+20 from B
B is -10,-20 from X
```

only says that `X` and `B` are `10,20` apart: `X` cannot be located and
the locator returns `null`.

### How it works

1. **Merge duplicates.** `MergeDuplicates` compares every pair of
   instructions. When two instructions say the same thing, one of them is
   dropped, and if they reveal that two names are the same place, the
   dropped name is replaced by the kept one in every instruction
   (`Substitute`). The names `X` and `SHOVEL` are always the ones kept. Two
   instructions are duplicates when:
   - they give the **same known coordinates** to the same location;
   - they are **midpoints of the same two locations**: their two locations
     are the same place;
   - they are **midpoints describing the same location with one location
     in common**: the other two locations are the same place;
   - they are **the same offset from the same location**: their two
     locations are the same place;
   - they are **the same offset describing the same location** from two
     locations: those two locations are the same place.

   Renaming can make new pairs match, so the comparison runs again until a
   whole pass removes nothing. In the puzzle input, the 801 instructions
   come down to 673.
2. **Propagate.** `BarrelOfQuantumUncertaintyLocator.Locate` goes over
   every offset and midpoint instruction, again and again, until a pass
   finds nothing new. Each coordinates found are added to the location as a
   `KnownInstruction`. An instruction is used:
   - **forwards**, when its location is unknown and every location it needs
     is known (as in Part 1);
   - **backwards**, when its location is known:
     - an offset `Y is dx,dy from A` gives `A = Y − (dx,dy)`;
     - a midpoint `Z is between A and B` with only one of `A` and `B`
       known gives the other one by reflection: `B = 2Z − A`.
3. **Solve the rest together.** If `X` is still unknown,
   `CoordinateEquation.Resolve` turns every offset and midpoint instruction
   into a linear equation between locations:
   - an offset gives `Y − A = (dx,dy)`;
   - a midpoint gives `2Z − A − B = 0`.

   Known locations are moved to the right-hand side as constants. The same
   coefficients apply to both axes, so each equation carries an `x` and a
   `y` right-hand side. The equations are then reduced by **Gaussian
   elimination** on whole numbers: each new equation is cleared of every
   location already used as a pivot, becomes the pivot of its first
   remaining location, and that location is cleared from the earlier
   pivots too. To stay on whole numbers, both equations are scaled by their
   coefficients divided by their greatest common divisor instead of
   dividing, with `BigInteger` so the scaled values cannot overflow.
   - An equation that comes down to `0 = 0` repeats the others and is
     skipped; one that comes down to `0 = (a,b)` with `(a,b) ≠ (0,0)` is a
     contradiction and stops the program.
   - At the end, a pivot equation with a single location left, `k·L =
     (a,b)`, gives `L = (a/k, b/k)`; a division that does not come out even
     stops the program. A pivot with other locations left depends on
     locations that cannot be pinned down, and stays unknown.

   Unlike the forward resolution, these equations treat a midpoint as an
   exact halfway point, with no truncation.

`Program.cs` prints the coordinates of `X`: **`14259,14236`** for the
puzzle input.

In the example above, the propagation finds nothing: `X` needs `B`, `B`
needs `X`, and nothing is known on that side. The equations are
`2X − B = (100,200)` and `B − X = (10,20)`. Eliminating `X` from the
second (twice the second plus the first) gives `B = (120,240)`; putting
that back into the first gives `2X = (220,440)`, so `X = (110,220)`.

#### Performance

Merging duplicates compares every pair of instructions, about 320,000
comparisons per pass over the 801 instructions, repeated until a pass
removes nothing. Propagation goes over the instructions until nothing
changes, and the elimination goes once over the offset and midpoint
instructions.
In the puzzle input, 468 locations are known at the end. The whole
program runs in well under a second; most of its output is the trace it
logs while resolving.

## Running

```bash
# Print where the barrel of quantum uncertainty is
dotnet run --project LavaFlows/LavaFlows.csproj

# Run the unit tests
dotnet test LavaFlows.UnitTests/LavaFlows.UnitTests.csproj
```
