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
│   ├── Handlers/IButton.cs                 # A button: turns one screen value into the next
│   ├── Handlers/Button.cs                  # Base class: the four-digit screen limit
│   ├── Handlers/ActionFactory.cs           # Parses a button label (e.g. `[*5]`) into its button
│   ├── Handlers/AppendButton.cs            # `[9]`: types digits after the screen
│   ├── Handlers/MultiplyButton.cs          # `[*5]`: multiplies the screen
│   ├── Handlers/DivideButton.cs            # `[/2]`: divides the screen, rounding down
│   ├── Handlers/ReplaceButton.cs           # `[1->9]`: replaces digits in the screen
│   ├── Handlers/BackspaceButton.cs         # `[bksp]`: removes the last digit
│   ├── Handlers/OctalButton.cs             # `[oct]`: converts the screen to base 8
│   ├── IO/ButtonsReader.cs                 # Reads the input line into a list of buttons
│   ├── Services/ReachableScreensFinder.cs  # Presses buttons until no new screen appears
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
   matching `IButton`, with its numbers parsed. An unknown label throws a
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

> The Part 1 code was replaced by the Part 2 solution. It can be found in
> commit `3deca19`.

`ReachableScreensFinder.FindReachableScreens` tried every sequence by brute
force:

1. **Press three buttons.** Three nested loops went over the buttons, so
   each of the `n³` sequences was tried, repeats included. Each button's
   `Execute` was applied in turn to the screen, starting at `0`.
2. **Group by screen.** Each result was stored as a `ButtonsSequence` (the
   final screen and the three buttons pressed) in a dictionary keyed by
   screen value, so sequences that reached the same number shared one entry.
3. **Sort.** The dictionary was returned ordered by screen value.

`Program.cs` added up the dictionary's keys, which were the distinct
reachable screens, and printed the total.

#### Performance

With nine buttons there are only 9³ = 729 sequences, so the brute force
ran instantly. Most buttons work on the screen's decimal digits, through
string conversions and `long.Parse`.

## Part 2 — Any number of presses

### Problem

The screen can now show **at most four digits**. A press that would need
more digits (`[9]`, `[*5]` or `[oct]` on a large enough number) does nothing,
and the screen keeps its number.

Starting from `0`, press **any number of buttons**, including none. Find
every number that can end up on the screen, and add up the **distinct**
ones.

### Example

With the same buttons `[9] [*9] [/2] [1->9] [oct] [bksp]`, the distinct
reachable screens add up to **35332647**.

For example, `9999` is reachable by pressing `[9]` four times, but a fifth
`[9]` leaves the screen at `9999`.

### How it works

There is no limit on the number of presses, so sequences can't be listed one
by one. But the screen has at most four digits, so there are at most 10,000
screens. `ReachableScreensFinder.FindReachableScreens` grows the set of
reachable screens until it stops changing:

1. **Start at `0`.** The set of known screens holds only `0`.
2. **Press every button on every known screen.** Each button's `Press` is
   applied to each known screen, and the results are added to the set.
3. **Repeat until nothing new appears.** When a round adds no screen, every
   screen reachable from the known ones is already known, so the set is
   complete.

Which buttons led to a screen doesn't matter, only the screen itself, so
the sequences of presses are never stored.

The four-digit limit lives in the `Button` base class: `ExceedsLimits`
checks the length of the new screen, and `AppendButton`, `MultiplyButton`
and `OctalButton` return the current screen when it is too long. The other
buttons can't make the screen longer.

`Program.cs` adds up the reachable screens and prints the total.

#### Performance

The puzzle input reaches 9,144 distinct screens. Each round presses all nine
buttons on every known screen, including the ones already handled in earlier
rounds, and the number of rounds is at most the number of presses needed to
reach the farthest screen. The whole search runs in well under a second.

## Running

```bash
# Print the sum of the distinct values reachable with a four-digit screen
dotnet run --project RhythmicFactory/RhythmicFactory.csproj

# Run the unit tests
dotnet test RhythmicFactory.UnitTests/RhythmicFactory.UnitTests.csproj
```
