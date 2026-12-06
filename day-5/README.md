# Day 5 — Rhythmic Factory

## Problem

The input is a single line of calculator buttons, separated by spaces. The
calculator's screen starts at `0`, and each button changes the number on the
screen:

| Button | Name | Effect on the screen | Example |
|--------|------|----------------------|---------|
| `[9]` | Digit | Types the number after the screen's digits | `12` → `129` |
| `[*5]` | Multiply | Multiplies the screen by the number | `12` → `60` |
| `[/2]` | Divide | Divides the screen by the number, rounding down | `13` → `6` |
| `[1->9]` | Replace | Replaces every occurrence of the first number in the screen's digits with the second | `121` → `929` |
| `[bksp]` | Backspace | Removes the last digit; a single digit becomes `0` | `129` → `12` |
| `[oct]` | Octal | Writes the screen in base 8 and reads those digits as a decimal number | `9` → `11` |

The puzzle input (`RhythmicFactory/Resources/input.txt`) has nine buttons:

```
[/2] [0->1] [1->9] [bksp] [*5] [2] [9] [*8] [oct]
```

## Solution

The solution is a .NET 11 console application (`RhythmicFactory`) with a
unit test project (`RhythmicFactory.UnitTests`).

```
day-5/
├── RhythmicFactory/
│   ├── Program.cs                          # Entry point: reads the buttons, prints the sum of the reachable screens
│   ├── Entities/ButtonsSequence.cs         # A screen value and the buttons pressed to reach it
│   ├── Handlers/IAction.cs                 # A button: turns one screen value into the next
│   ├── Handlers/ActionFactory.cs           # Parses a button label (e.g. `[*5]`) into its action
│   ├── Handlers/AddAction.cs               # `[9]`: types digits after the screen
│   ├── Handlers/MultiplyAction.cs          # `[*5]`: multiplies the screen
│   ├── Handlers/DivideAction.cs            # `[/2]`: divides the screen, rounding down
│   ├── Handlers/ReplaceAction.cs           # `[1->9]`: replaces digits in the screen
│   ├── Handlers/BackspaceAction.cs         # `[bksp]`: removes the last digit
│   ├── Handlers/OctalAction.cs             # `[oct]`: converts the screen to base 8
│   ├── IO/ButtonsReader.cs                 # Reads the input line into a list of actions
│   ├── Services/ReachableScreensFinder.cs  # Tries every sequence of three buttons
│   └── Resources/input.txt                 # Puzzle input, embedded in the assembly
└── RhythmicFactory.UnitTests/
    └── Services/
        └── ReachableScreensFinderTests.cs
```

The solution starts with these steps:

1. **Load the input.** `input.txt` is compiled into the assembly as an
   embedded resource. `Program.cs` opens it with
   `Assembly.GetManifestResourceStream`, so the program needs no file path at
   run time.
2. **Read.** `ButtonsReader.ReadAsync` reads the line, splits it on spaces
   and passes each label to `ActionFactory.Create`. The factory matches the
   label against one regular expression per kind of button and returns the
   matching `IAction`, with its numbers parsed. An unknown label throws a
   `NotSupportedException`.

## Part 1 — Three presses

### Problem

Starting from `0`, press **exactly three buttons**. The same button can be
pressed more than once. Find every number that can end up on the screen,
and add up the **distinct** ones.

### Example

With the buttons `[9] [*9] [/2] [1->9] [oct] [bksp]`, pressing
`[9] [oct] [*9]` gives:

| Press | Screen |
|-------|--------|
| | `0` |
| `[9]` | `9` |
| `[oct]` | `11` |
| `[*9]` | `99` |

The 216 sequences of three presses reach 22 distinct screens:

```
0, 1, 2, 4, 5, 8, 9, 11, 13, 36, 40, 49, 81, 89, 99, 119, 121, 143, 729, 819, 891, 999
```

Their sum is **4268**.

### How it works

`ReachableScreensFinder.FindReachableScreens` tries every sequence by brute
force:

1. **Press three buttons.** Three nested loops go over the buttons, so each
   of the `n³` sequences is tried, repeats included. Each button's
   `Execute` is applied in turn to the screen, starting at `0`.
2. **Group by screen.** Each result is stored as a `ButtonsSequence` (the
   final screen and the three buttons pressed) in a dictionary keyed by
   screen value, so sequences that reach the same number share one entry.
3. **Sort.** The dictionary is returned ordered by screen value.

`Program.cs` adds up the dictionary's keys, which are the distinct reachable
screens, and prints the total.

#### Performance

With nine buttons there are only 9³ = 729 sequences, so the brute force
runs instantly. Most buttons work on the screen's decimal digits, through
string conversions and `long.Parse`.

## Running

```bash
# Print the sum of the distinct screens reachable in three presses
dotnet run --project RhythmicFactory/RhythmicFactory.csproj

# Run the unit tests
dotnet test RhythmicFactory.UnitTests/RhythmicFactory.UnitTests.csproj
```
