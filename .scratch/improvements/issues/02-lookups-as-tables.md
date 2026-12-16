# 02: Rewrite the breed names, tech names, and life index bands as tables

Status: ready-for-agent

Blocked by: 01

Parent: [spec](../spec.md)

## What to build

Replace `MRUtilities`' nested `switch` statements with plain C# tables, changing nothing any function returns.

- **First, pin the values outside 0–22.** The golden file covers breed values 0–22. A `switch` falls through to a placeholder for a value it doesn't know, but an array lookup would throw. So before touching `MRUtilities`, add tests that pin what `FormatBreedName` and the ten `Get…TechName` functions return today for -1, 23, and 255, as main and as sub breed. Run them against today's code, so they record what it does rather than what the rewrite does.
- **The tables, in `MRUtilities`:**
  - Breed names, keyed by main breed and sub breed, with today's placeholders (`??`, `???`) where the game has no such pair.
  - Tech names: one row of ten per main breed, in a fixed slot order (Hit1, Hit2, Heavy1, Heavy2, Wither1, Wither2, Ranged1, Ranged2, Special1, and Special2).
  - The life index bands: each band's range, the weeks-lost text, and the color, with today's "???" in blue above the last band.
  - No data file and no new classes.
- **The public functions keep their names and signatures,** so their callers and the golden-file test don't change. Keep the explanatory notes in the code (Fenrick's and Soken's, and the "Gia" one), moved beside the table each one explains.
- **The life index tooltip** is built from the bands table by a function in `MRUtilities`, and the main window uses it. Its text stays exactly as today's, and the comment asking to keep the tooltip in step with the calculation goes.
- **Tests:** the out-of-range tests above, and one that pins the tooltip's text to today's.

## Acceptance criteria

- [ ] The out-of-range tests pass against the code before the rewrite and after it.
- [ ] `AdvancedViewer.Tests/Golden/Lookups.txt` is unchanged, and the golden-file test passes.
- [ ] No `switch` over breeds remains in `MRUtilities`.
- [ ] The tooltip test passes, and the main window has no hand-typed life index chart.
- [ ] `dotnet build` shows no warnings, and `dotnet test` passes.
- [ ] By hand: the life index tooltip reads as before.

## User stories covered

13, 14

## Comments
