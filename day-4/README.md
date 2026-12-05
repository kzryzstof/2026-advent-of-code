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
│   ├── IO/InstructionsReader.cs        # Reads the barcodes from the input stream, one per line
│   ├── Services/InstructionsSolver.cs  # Finds the shortest instruction for a barcode
│   ├── Services/WildcardExpander.cs    # Lists every way to replace the wildcards with colors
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
2. **Read.** `InstructionsReader.ReadAsync` reads the stream line by line and
   returns each line as a barcode.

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

## Running

```bash
# Print the instructions and the total cost
dotnet run --project PerilousPier/PerilousPier.csproj

# Run the unit tests
dotnet test PerilousPier.UnitTests/PerilousPier.UnitTests.csproj
```
