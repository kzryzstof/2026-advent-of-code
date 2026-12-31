# Day 8 — Word Pass

## Problem

A password is grown from a short seed word. Starting from the seed, the
word is extended one step at a time: at step `k` (starting at 0), the
`k + 1` letters that start at position `k` are read, reversed, and appended
to the end of the word.

The password is a slice of that ever-growing word, given by a start
position (counting from 1) and a length.

The puzzle input (`WordPass/Resources/input.txt`) holds the three
parameters:

```
Seed: hqrnpjkg
Password start: 1244
Password length: 16
```

## Solution

The solution is a .NET 11 console application (`WordPass`) with a unit
test project (`WordPass.UnitTests`).

```
day-8/
├── WordPass/
│   ├── Program.cs                     # Entry point: generates the password and prints it
│   ├── Entities/Parameters.cs         # The seed, the start position and the length of the password
│   ├── Services/PasswordGenerator.cs  # Grows the word from the seed and extracts the password
│   └── Resources/input.txt            # Puzzle input, embedded in the assembly
└── WordPass.UnitTests/
    └── Services/PasswordGeneratorTests.cs
```

Unlike the other days, there is no reader yet: the three parameters are
copied from `input.txt` into `Program.cs`, and the embedded input is not
read at run time.

## Part 1 — Password

### Problem

Grow the word from the seed until it reaches the requested slice, then
return the `Password length` letters that start at `Password start`.

### Example

With the seed `abcde`, the first steps are:

| Step | Letters read | Reversed | Word |
|------|--------------|----------|------|
| 0 | `a` | `a` | `abcdea` |
| 1 | `bc` | `cb` | `abcdeacb` |
| 2 | `cde` | `edc` | `abcdeacbedc` |
| 3 | `deac` | `caed` | `abcdeacbedccaed` |
| 4 | `eacbe` | `ebcae` | `abcdeacbedccaedebcae` |

Carrying on until the word is long enough, the 8 letters that start at
position 60 are **`dceacbed`**.

### How it works

`PasswordGenerator.Generate` keeps the word in a `StringBuilder`, sized up
front for the slice it needs. At each step it copies the letters from
`startIndex` to `startIndex + length`, reverses them with `Array.Reverse`,
appends them, then moves `startIndex` and `length` forward by one. It
stops as soon as the word is longer than `Password start + Password
length`, and returns the slice that starts at index `Password start - 1`.

`Program.cs` prints the result: **`pqrpnrkjpnhgkjpq`** for the puzzle
input.

#### Performance

Step `k` appends `k + 1` letters, so the word grows quadratically: the
puzzle input needs only 50 steps to go past the 1,260 letters it needs, and
the program runs instantly.

## Running

```bash
# Print the password
dotnet run --project WordPass/WordPass.csproj

# Run the unit tests
dotnet test WordPass.UnitTests/WordPass.UnitTests.csproj
```
