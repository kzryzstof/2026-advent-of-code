# Day 2 — Fulminating Farmland

## Problem

A route visits waypoints laid out in a fixed loop of six colors:

```
r → o → y → g → b → v → (back to r)
```

Each waypoint is one step from the next, and travel only goes forward around
the loop. The route always starts at `r`.

The puzzle input is a single line of color letters
(`FulminatingFarmland/Resources/input.txt`, 1,067 instructions). Each letter
is the next waypoint to reach.

Moving from the current waypoint to the next one costs:

| Situation | Distance |
|-----------|----------|
| The next waypoint is further along the loop | The number of steps forward to reach it |
| The next waypoint comes earlier in the loop | Go forward to the end of the loop and wrap around: `6 − (current − next)` |
| The next waypoint is the current one | A full lap of the loop: `6` |

## Solution

The solution is a .NET 11 console application (`FulminatingFarmland`) with a
unit test project (`FulminatingFarmland.UnitTests`).

```
day-2/
├── FulminatingFarmland/
│   ├── Program.cs                   # Entry point: reads the input, prints both answers
│   ├── Constants.cs                 # The waypoint loop, "roygbv", and the reordering sequence, "rvbgyo"
│   ├── IO/InstructionsReader.cs     # Reads the instruction line from the input stream
│   ├── Services/ProgramRunner.cs    # Reorders the instructions and sums the distance
│   └── Resources/input.txt          # Puzzle input, embedded in the assembly
└── FulminatingFarmland.UnitTests/
    └── Services/ProgramRunnerTests.cs
```

Both parts share the same first steps:

1. **Load the input.** `input.txt` is compiled into the assembly as an
   embedded resource. `Program.cs` opens it with
   `Assembly.GetManifestResourceStream`, so the program needs no file path at
   run time.
2. **Read.** `InstructionsReader.GetInstructionsAsync` reads the first line
   of the stream and returns it as a string, one character per instruction.

## Part 1 — Follow the route

### Problem

Find the **total distance** travelled to follow every instruction in the
given order.

### Example

For the instructions `obbvb`, starting at `r`:

| From | To | Distance |
|------|----|----------|
| r | o | 1 |
| o | b | 3 |
| b | b | 6 (full lap) |
| b | v | 1 |
| v | b | 5 (wraps around) |

The total distance is `1 + 3 + 6 + 1 + 5 = 16`.

### How it works

`ProgramRunner.Run` starts at the first waypoint of `Constants.Pattern`
(`r`). For each instruction, it finds the position of the current and next
waypoints in the pattern and adds the distance from the table above. The next
waypoint then becomes the current one. `Program.cs` prints the total as a
`long`.

This runs in O(n) time for n instructions, since the pattern has a fixed
length of 6.

## Part 2 — Reorder the route

### Problem

The instructions can be visited in any order. Find the order that gives the
**longest** total distance, and report that distance.

### Example

For the instructions `rybryb`, the longest order is `rrbbyy`:

| From | To | Distance |
|------|----|----------|
| r | r | 6 (full lap) |
| r | r | 6 (full lap) |
| r | b | 4 |
| b | b | 6 (full lap) |
| b | y | 4 (wraps around) |
| y | y | 6 (full lap) |

The total distance is `6 + 6 + 4 + 6 + 4 + 6 = 32`. Followed in the given
order, the same instructions only cover 16.

### How it works

`ProgramRunner.Optimize` builds the longest route. Only how many times each
color appears matters, not where it appears, so it goes through the colors
in `Constants.OptimizedWaypointsPattern` (`rvbgyo`) and, for each color:

1. counts how many instructions are that color, with `Count`;
2. appends the color that many times, with `StringBuilder.Append(char, int)`.

A color that doesn't appear in the input has a count of 0, so nothing is
appended for it. `Program.cs` then passes the reordered instructions to
`ProgramRunner.Run`, the same method as in Part 1, and prints the total.

This runs in O(n) time for n instructions: `Optimize` counts through the
instructions once per color, and there are only 6 colors.

### Why this order is the longest

No single move can cost more than 6, and only a repeated waypoint (a full
lap) costs exactly 6. So the route is longest when:

- **Same colors are grouped together.** Every instruction after the first of
  its group is a full lap, worth 6. With k colors, there are only k changes
  of color, or k − 1 if the first group is `r`, the starting waypoint.
- **Color changes go one step backwards.** A move to the waypoint just
  before the current one wraps almost all the way around, worth 5. The
  sequence `rvbgyo` is the loop walked backwards from `r`, so each change
  costs 5. A change that skips a missing color costs less: in the puzzle
  input, `g` never appears, so the change from `b` to `y` costs 4.

## Running

```bash
# Print both answers
dotnet run --project FulminatingFarmland/FulminatingFarmland.csproj

# Run the unit tests
dotnet test FulminatingFarmland.UnitTests/FulminatingFarmland.UnitTests.csproj
```
