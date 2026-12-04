# 02: Pin MRUtilities' behavior with tests

Status: ready-for-agent

Blocked by: 01

Parent: [spec](../spec.md)

## What to build

Characterization tests for `MRUtilities`: they pin what the code does today, so ticket 03 and the later rewrite into tables can show they changed nothing. Don't change `MRUtilities` in this ticket.

- **Cases for each function the windows call with real values:**
  - `CalculateLoyalty`, including spoil or fear alone at 100 and a sum over 100.
  - `CalculateLifeIndex`: each band's text and color, the band edges, and above 15 ("???" in blue).
  - `CalculateLevel1Percentage`, `CalculateLevel2Percentage`, and `CalculateSpecialPercentage`, including below 0%, the edges, and above 100%.
  - `FormatGameDate`, including the month read as hex (16 is Oct), a month it doesn't know, and the year from its two bytes.
  - `FormatAge`, `FormatLifeSpan`, `FormatPlayerMoney`, and `FormatBreed`, including the "???" breeds 20–22.
- **A golden-file test for the lookups:** write every output of `FormatBreedName` (every main and sub breed, 0–22 each) and of the ten `Get…TechName` functions (every main breed) to text, and compare it with a committed golden file. Generate the golden file once from today's code. On a mismatch, the test's message should say how to see the difference.
- **Anything that looks wrong** gets listed in this ticket's Comments as a side finding, not fixed.

## Acceptance criteria

- [ ] Every function listed above has tests, and they pass against today's `MRUtilities`.
- [ ] The golden-file test covers `FormatBreedName` for every breed pair and every `Get…TechName` for every main breed.
- [ ] Changing any one lookup output by hand makes the golden-file test fail (checked, then undone).
- [ ] `MRUtilities.cs` is unchanged.

## User stories covered

7

## Comments
