# 02: Pin MRUtilities' behavior with tests

Status: resolved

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

- [x] Every function listed above has tests, and they pass against today's `MRUtilities`.
- [x] The golden-file test covers `FormatBreedName` for every breed pair and every `Get…TechName` for every main breed.
- [x] Changing any one lookup output by hand makes the golden-file test fail (checked, then undone).
- [x] `MRUtilities.cs` is unchanged.

## User stories covered

7

## Comments

### Checks (2026-12-04)

- **The expected values** in `MRUtilitiesTests` were worked by hand from the notes in `MRUtilities` and the game's rules, such as the notes' worked life index (stress 19 and fatigue 84 give 5) and their hex month and year, not computed the way the code does. All 90 cases passed on the first run, against the code before the two fixes below. After the tech-chance fix, exactly the 14 rows that pinned the old numbers failed. They were rewritten for the corrected rule, at its new edges.
- **The golden file,** `AdvancedViewer.Tests/Golden/Lookups.txt`, has 759 lines: `FormatBreedName` for all 23 × 23 main and sub breeds, and the ten `Get…TechName` functions for all 23 main breeds. It was generated once, from the test's own output, with the golden file missing, so the test failed first and wrote `Lookups.actual.txt`. Each output is quoted, so a blank name would show as `""` and no line ends in a space an editor might strip. It was generated again after the blank breed names below were filled in, and the only difference was those eight lines.
- **Every breed the game has gets a name:** the game's own monster table, extracted with the memory-snapshot tool, has 231 distinct main and sub breed pairs. `FormatBreedName` names each of them, and gives `"??"` or `"???"` only to pairs the game doesn't have.
- **A changed lookup fails:** changing Henger's Hit 1 tech from "Saber (I)" to "Sabre (I)", Dino/Gali's breed name from "Goldy" to "Goldie", and, after the fix, Ape/Plant's from "Pepe" to "Pepé", each failed only the golden-file test. The `git diff --no-index` command in its message showed exactly the changed line. Then undone.
- **This ticket leaves `MRUtilities.cs` unchanged:** its commit doesn't touch the file. The three commits before it, which fill in the blank breed names, fix the tech chances, and tidy `FormatGameDate`'s month and year code, are separate. The tidy-up changes no output: every game-date row passes on it unchanged.
- `dotnet build` shows 0 warnings, and `dotnet test` runs 113 tests, all passing.

### Side findings (2026-12-04)

- **Fixed in its own commit, before this ticket's: eight breed pairs showed an empty breed name.** They were Henger with Dino, Golem, Gali, or Monol, and Ape with Golem, Hare, Gali, or Plant, including Henger/Gali, the fixture's own monster. The repo owner read their names off the game's own monster viewer: Omega, Gia, Proto, Reformer, Stone Ape, George, Great Ape, and Pepe. "Gia" is the game's own mistranslation of "Gaia": the viewer matches the game, and a comment in the code says why.
- **Fixed in its own commit, before this ticket's: the tech chances were one point too high.** The code's notes said the roll is 1 to 99, and the code subtracted 1 for it. The repo owner confirmed with a community reference and the notes' author that the roll is 0 to 99. With 100 equally likely rolls, the chance at a total of 150 + n is exactly n%, which is what the notes' table of edges already said (1% at 151, 100% at 250). The fix drops the extra 1 from both minimums and corrects the notes. The same commit deletes the Training Calculator's commented-out copy of the old calculation.

Pinned by the tests as they are, not fixed:

- **`FormatBreed` only hides the special breeds' names in the sub breed:** a main breed of 20–22 shows as "Unk1" to "Unk3", not "???". The `FormatBreedName` notes say the game has no special main breeds, so this may never show.
- **An unknown month blanks the whole date:** `FormatGameDate` returns just "???", dropping the week and year, where the other fields keep what they know. The repo owner says that's on purpose: "???" stands out in the viewer, so a player who sees it can report that something reads wrong.
