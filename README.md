# 2026 Advent of Code

This repository contains my solutions for the **Advent of Code 2026** programming puzzles, implemented in C# on .NET 11.

Each day lives in its own folder (`day-1`, `day-2`, `day-3`, `day-4`, `day-5`, `day-6`, `day-7`, `day-8`, `day-9`, …) with its own solution file, a console application that holds the core logic, and a unit test project.

## Structure

- `day-1/` – solution for Day 1, Dusty Shed (most and least common container IDs). See [`day-1/README.md`](day-1/README.md) for full details.
- `day-2/` – solution for Day 2, Fulminating Farmland (distance around a loop of colored waypoints, and the order that makes it longest). See [`day-2/README.md`](day-2/README.md) for full details.
- `day-3/` – solution for Day 3, Foggy Forest (squares formed by trees, upright then in any orientation). See [`day-3/README.md`](day-3/README.md) for full details.
- `day-4/` – solution for Day 4, Perilous Pier (shortest repeating instruction that prints each barcode). See [`day-4/README.md`](day-4/README.md) for full details.
- `day-5/` – solution for Day 5, Rhythmic Factory (distinct numbers a microwave can show after three button presses, then after any number of presses on a four-digit screen). See [`day-5/README.md`](day-5/README.md) for full details.
- `day-6/` – solution for Day 6, Obscured Airfield (the light at the center of a shuffled grid of wired lights). See [`day-6/README.md`](day-6/README.md) for full details.
- `day-7/` – solution for Day 7, Lava Flows (the coordinates of a shovel, worked out from a chain of relative locations). See [`day-7/README.md`](day-7/README.md) for full details. (I got help from Codex for the last equation solving for part 2 - Got stuck for few weeks)
- `day-8/` – solution for Day 8, Word Pass (a password sliced out of a word grown from a seed by appending reversed copies of its own letters). See [`day-8/README.md`](day-8/README.md) for full details.
- `day-9/` – solution for Day 9, Peaceful Parlor (repairing the damaged tiles of a circuit board and working out how long it takes to print; Part 1 so far). See [`day-9/README.md`](day-9/README.md) for full details.

Each day generally includes:

- A console application (`DustyShed`, `FulminatingFarmland`, `FoggyForest`, `PerilousPier`, `RhythmicFactory`, `ObscuredAirfield`, `LavaFlows`, `WordPass`, `PeacefulParlor`, …) with:
  - `Program.cs` – the entry point, which reads the input and prints the answers;
  - `IO/` – the reader that parses the puzzle input (Day 8 has none yet: its parameters are set in `Program.cs`);
  - `Services/` – the puzzle logic;
  - `Resources/input.txt` – the puzzle input, embedded in the assembly so no file path is needed at run time.
- A unit test project (`*.UnitTests`) using xUnit and AwesomeAssertions.

## Running a day

To run a given day, `cd` into the corresponding folder and call `dotnet run` on its console application:

```bash
cd day-1
dotnet run --project DustyShed/DustyShed.csproj
```

and `dotnet test` on its test project:

```bash
cd day-1
dotnet test DustyShed.UnitTests/DustyShed.UnitTests.csproj
```

Replace `day-1` and `DustyShed` with the folder and project names of another day to run it. Each day's `README.md` lists its exact commands.
