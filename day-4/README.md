# Day 4 — Perilous Pier

## Problem

Each line of the input is a barcode: a sequence of colors, one character per
color, from these six:

| Character | Color |
|-----------|-------|
| `r` | Red |
| `o` | Orange |
| `y` | Yellow |
| `g` | Green |
| `b` | Blue |
| `v` | Violet |

A `?` is a wildcard: that position can be any of the six colors.

```
?ooo
??b??g?
???
g??y?vo?
```

The puzzle input is the list of barcodes
(`PerilousPier/Resources/input.txt`, 3,957 barcodes, 2 to 8 characters
each).

## Solution

The solution is a .NET 11 console application (`PerilousPier`) with a unit
test project (`PerilousPier.UnitTests`).

```
day-4/
├── PerilousPier/
│   ├── Program.cs                      # Entry point: reads the input, prints each instruction and the total cost
│   ├── Entities/Colors.cs              # The six supported colors and the wildcard character
│   ├── Entities/WildcardState.cs       # Position and current color of one wildcard during the search
│   ├── IO/InstructionsReader.cs        # Reads the whole input as a single barcode
│   ├── Services/InstructionsSolver.cs  # Finds the shortest instruction for a barcode
│   ├── Services/LookAheadValidator.cs  # Rejects a length whose prefix clashes with the next block
│   ├── Services/WildcardExpander.cs    # Lists the ways to replace the wildcards that fit the whole barcode
│   ├── Services/BarcodeMatcher.cs      # Checks an instruction against one stretch of the barcode
│   └── Resources/input.txt             # Puzzle input, embedded in the assembly
└── PerilousPier.UnitTests/
    └── Services/
        ├── InstructionsSolverTests.cs
        └── WildcardExpanderTests.cs
```

The solution starts with these steps:

1. **Load the input.** `input.txt` is compiled into the assembly as an
   embedded resource. `Program.cs` opens it with
   `Assembly.GetManifestResourceStream`, so the program needs no file path at
   run time.
2. **Read.** `InstructionsReader.ReadAsync` reads the barcodes from the
   stream. In Part 1 it returned each line as a barcode; for Part 2 it
   returns the whole input as one barcode (see below).

## Part 1 — The cheapest instructions

### Problem

A barcode is printed by repeating an instruction, a sequence of colors, until
the barcode is full. The last repetition can be cut short. The printed colors
must match the barcode, where a `?` matches any color. The cost of an
instruction is its length.

Find the **shortest instruction** for each barcode, and add up their costs.

### Example

| Barcode | Shortest instruction | Printed | Cost |
|---------|----------------------|---------|------|
| `rgbrgbrgbr` | `rgb` | `rgb` `rgb` `rgb` `r` | 3 |
| `?rv` | `vr` | `vr` `v` | 2 |
| `ov` | `ov` | `ov` | 2 |
| `v?` | `v` | `v` `v` | 1 |
| `???` | `r` | `r` `r` `r` | 1 |

For `?rv`, an instruction of length 1 can't work, since the barcode has both
`r` and `v`. With length 2, the instruction is printed at positions 0–1 and
again at position 2. Position 1 forces its second color to be `r`, and
position 2 forces its first color to be `v`, which gives `vr`.

### How it works

`InstructionsSolver.Solve` tries instruction lengths from shortest to
longest and returns the first instruction that works:

1. **Handle the all-wildcard barcode.** If every position is `?`, any single
   color works, so it returns `r`.
2. **Pick the shortest length to try.** If the barcode has wildcards, an
   instruction must contain every distinct color in the barcode, so the
   length starts at that count. Otherwise it starts at 1.
3. **Take the candidate.** For a length `L`, the instruction is printed first
   over the barcode's first `L` positions, so it must match the barcode's
   prefix of length `L`. That prefix is the candidate.
4. **Fill in the wildcards.** `WildcardExpander.EnumerateVariants` lists
   every way to replace the candidate's `?`s with colors, from `r` to `v`. A
   candidate with `k` wildcards gives 6^k variants.
5. **Check each variant.** `ProducesBarcodeWhenRepeated` steps through the
   barcode in blocks of `L` positions. For each block,
   `BarcodeMatcher.IsCompatible` turns that block into a regular expression,
   replacing each `?` with `[roygbv]`, and matches it against the start of
   the variant. The last block can be shorter than `L`, so only its first
   positions are compared. If every block matches, the variant is the
   answer.

If no variant of length `L` works, it tries `L + 1`. The barcode itself,
with its wildcards filled in, always works, so the search ends at the
barcode's length at the latest.

`Program.cs` prints the instruction and cost for each barcode, followed by
the total cost.

#### Performance

Barcodes are at most 8 characters long, so a length has at most 6^8
(about 1.7 million) variants, and in practice far fewer, since most
candidates have only a few wildcards. A new regular expression is built for
every block that is checked.

## Part 2 — One long barcode

### Problem

The lines of the input are no longer separate barcodes: joined end to end,
they form **a single barcode** of 20,000 characters, 13,409 of which are
wildcards. Find the shortest instruction for that barcode and its cost.

### Example

```
rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r
```

This 70-character barcode needs an instruction of length 16. Lining the
barcode up in rows of 16 shows that every column has at most one distinct
color, so each column gives one color of the instruction:

```
rro???g?g?????r?
??????g???yy?v?o
???vb?g???y??v?o
r????r?o????????
r??v?r
```

The columns give `rrovbrgog?yy?vro`. The tenth column is all wildcards, so
any color works there; the solver picks `r`, which gives
`rrovbrgogryyrvro`.

### How it works

The Part 1 search can't handle this barcode: the prefix of length `L` has
roughly two wildcards in three, so trying all 6^k fills of its `k` wildcards
is far out of reach. Part 2 keeps the same length-by-length loop and adds
three changes:

1. **Read one barcode.** `InstructionsReader.ReadAsync` reads the stream to
   the end, removes the line breaks and returns the result as a single
   barcode.
2. **Skip lengths that clash early.** Before filling any wildcard,
   `LookAheadValidator.IsValid` compares the candidate (the prefix of length
   `L`) with the next `L` positions of the barcode. If a position has two
   different colors, neither a `?`, no fill can fix it, so the solver moves
   on to `L + 1`.
3. **Fill the wildcards one at a time, checking each against the whole
   barcode.** `WildcardExpander.EnumerateVariants` now takes the barcode as
   well as the candidate. It fills the wildcards from left to right,
   recursively, keeping each wildcard's position and current color in a
   `WildcardState`. Before keeping a color for the wildcard at position `i`,
   `IsLookAheadValid` checks every position `i + L`, `i + 2L`, … of the
   barcode: they're all printed with the same instruction color, so any
   non-`?` there must be that color. A color that fails is dropped at once,
   along with every combination of the wildcards after it.

Each variant that comes out of the expander already agrees with every column
it fills, and `ProducesBarcodeWhenRepeated` still checks the whole barcode
before the variant is returned.

#### Performance

Each wildcard position now has at most one color that fits its column, or
all six when the column is entirely wildcards. Most wrong colors are cut off
as soon as they're tried instead of being multiplied out, so the search
grows with the length of the barcode rather than exponentially with the
number of wildcards. The variants are still produced in order from `r` to
`v`, so a column with no fixed color gets `r`.

## Running

```bash
# Print the instruction and the cost for the input
dotnet run --project PerilousPier/PerilousPier.csproj

# Run the unit tests
dotnet test PerilousPier.UnitTests/PerilousPier.UnitTests.csproj
```
