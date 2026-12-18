# 02: Rewrite the breed names, tech names, and life index bands as tables

Status: resolved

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
- **The public functions keep their names and signatures,** so their callers and the golden-file test don't change. Keep the explanatory notes in the code (Fenrick's and EntityMike's, and the "Gia" one), moved beside the table each one explains.
- **The life index tooltip** is built from the bands table by a function in `MRUtilities`, and the main window uses it. Its text stays exactly as today's, and the comment asking to keep the tooltip in step with the calculation goes.
- **Tests:** the out-of-range tests above, and one that pins the tooltip's text to today's.

## Acceptance criteria

- [x] The out-of-range tests pass against the code before the rewrite and after it.
- [x] `AdvancedViewer.Tests/Golden/Lookups.txt` is unchanged, and the golden-file test passes.
- [x] No `switch` over breeds remains in `MRUtilities`.
- [x] The tooltip test passes, and the main window has no hand-typed life index chart.
- [x] `dotnet build` shows no warnings, and `dotnet test` passes.
- [x] By hand: the life index tooltip reads as before.

## User stories covered

13, 14

## Comments

### Decisions (2026-12-16)

- **Main breeds 20–22 have no row in the breed names table.** `FormatBreedName` gives `???` for any main breed without a row, which covers them as well as values such as -1 and 255.
- **The tech names table keeps rows for main breeds 20–22,** since today's lookups give `??? UNK1 ???` and the like for them, not `N / A`.
- **A private `TechSlot` enum names the ten columns** of the tech names table, so each `Get…TechName` reads as its slot rather than an index.
- **The bands table holds weeks lost as a number,** not text, so the tooltip can line the numbers up on their sign. "week" or "weeks" follows from the number.
- **Weeks lost are written in the invariant culture.** Some cultures, such as Swedish, write a negative number with "−" (U+2212), which would have changed both the field and the tooltip. A test pins this under `sv-SE`. The review found it.

### Checks (2026-12-16)

- The out-of-range tests passed against the code before the rewrite, and pass after it.
- `Golden/Lookups.txt` is unchanged, and the golden-file test passes.
- The only `switch` left in `MRUtilities` is the game date's month.
- `dotnet build` shows 0 warnings, and `dotnet test` runs 174 tests, all passing. Both were built into a separate output folder, since a running copy of the viewer held the default one.
- By hand: the life index tooltip reads as before.
