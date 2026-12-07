# Advent of Code

*English · [Türkçe](README.tr.md)*

My [Advent of Code](https://adventofcode.com) solutions, plus a few lines about each day.

## Solutions

| Year | Day | C# | TypeScript | Rust |
|------|-----|----|------------|------|
| 2026 | [1](2026/day1) | ✓ | ✓ | ✓ |
| 2026 | [2](2026/day2) | ✓ | ✓ | ✓ |
| 2026 | [3](2026/day3) | ✓ |   |   |
| 2026 | [4](2026/day4) | ✓ |   |   |
| 2026 | [5](2026/day5) | ✓ | ✓ |   |
| 2026 | [7](2026/day7) | ✓ |   |   |

## Running

From a day folder:

```sh
dotnet run csharp/solution.cs
node typescript/solution.ts
rustc rust/solution.rs -o rust/solution && rust/solution
```

The C# solutions also take an input path as the first argument, which is handy for running the examples from the puzzle text.

---

## 2026

### Day 1

A list of numbers, lots of them repeating. Part one: multiply the three that show up most. Part two: the three that show up least. I just counted how often each number appears and sorted. A nice warm-up.

### Day 2

A long string of colors on a six-color wheel that only turns forward. Part one adds up the turning cost in the given order. In part two you pick the order yourself, and I just took the longest step I could every time. Greedy, but it worked.

### Day 3

A map full of trees. Count the squares with a tree on every corner. Part one was easy: for every tree, try every size. In part two the squares can be tilted, so I took every pair of trees as one side and turned it 90° to find the other two corners. Each square gets found four times, so I divided by four at the end.

### Day 4

Damaged barcodes with unreadable spots, and a printer that repeats its instructions over and over. The question is the shortest instruction list that works. I tried lengths 1, 2, 3… and stopped at the first one that didn't clash with the known colors. The twist in part two: the whole file was one huge barcode. Glue the lines together, run the same code, done. My favorite moment so far.

### Day 5

A fancy microwave with strange buttons: append, multiply, divide, swap digits, octal, backspace. Which numbers can you reach from 0? Part one allows three presses, so I just pressed every button on every value three times over. In part two you can press as much as you like, but the screen only fits four digits. I kept pressing and only carried new numbers forward until nothing new showed up. Each button is its own small class, and the four-digit limit lives in the microwave.

### Day 7

A crumpled note full of places: some at fixed coordinates, some a step away from another place, some exactly halfway between two others. Where's the shovel? Plenty of the lines have nothing to do with the shovel, and some places are written down twice. I didn't build anything clever for that. I just went down the list over and over, filling in every place I could, until the shovel showed up.
