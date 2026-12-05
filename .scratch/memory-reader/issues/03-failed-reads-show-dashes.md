# 03: Show `---` for a failed read and anything computed from it

Status: resolved

Blocked by: 01, 02

Parent: [spec](../spec.md)

## What to build

Stop a failed read from showing another field's value.

- **`Win32GameMemory`:** a read fails when `ReadProcessMemory` returns false or reads fewer bytes than asked. Each read gets its own buffer, replacing the shared 4-byte one.
- **`ActiveMonsterData` and `GameData`:** fields become `int?`; `GameReader` sets `null` for a failed read.
- **`MRUtilities`:** the functions the windows call take `int?` and return `---` when any input is `null`:
  - loyalty, life index, the three training percentages, date, age, money, lifespan, breed, breed name, and the ten tech names.
  - Life index's color for `null` is the blank background (`SystemColors.Control`), as when the game isn't found.
- **The main window:** each field shows `---` on its own, and so does the stat total if any stat failed.
- **Both windows' percentages:** show `---` with no `%` after it, in the embedded training panel and the Training Calculator.
- **Tests:** a `null` case for every function changed above, and `GameReader` tests that a read outside the fixture slices gives `null`. Every test from ticket 02 still passes unchanged.

## Acceptance criteria

- [x] `dotnet build` shows no warnings and `dotnet test` passes, including every ticket 02 test and the golden file, unchanged.
- [x] Every `MRUtilities` function the windows call has a `null` test returning `---`.
- [x] A `GameReader` test shows a failed read gives `null` and doesn't take another field's value.
- [x] By hand, with the game running: with one field's offset temporarily pointed outside the game's image, that field and everything computed from it show `---` (no `%`), and every other field shows its value. Don't commit that change.
- [x] By hand, with the game running: with no failure, the viewer and the Training Calculator show the same values as before this ticket.

## User stories covered

1, 2

## Comments

### Decisions (2026-12-04)

- **The golden-file test changed by one word, twice: its delegate type.** It passed the ten tech-name functions as `Func<int, string>`, and C# won't bind a method taking `int?` to a delegate taking `int`. The repo owner chose the appropriate change over the letter of "unchanged": the delegate is now `Func<int?, string>`. The alternative was ten `int` overloads kept only so a test compiles. The golden file itself is unchanged, and every other ticket 02 test is unchanged: the diff only adds to them.
- **Two more `MRUtilities` helpers, so the windows' own `---` rules are tested too:** `FormatValue(int?)` shows a plain field (a stat, stress, the stat total) as its number or `---`, and `FormatPercentage(string)` adds ` %` to a tech chance unless it's `---`. The repo owner chose this over null checks in the windows, for the spec's reason: a rule in a window is untested.
- **`MRUtilities.NoValue`** holds the `---` text.
- **`FakeGameMemory` returns `null` for a read outside its slices,** as the real memory now does, where it used to throw. A reader that reads the wrong bytes still fails its test, since `null` isn't the expected value. It takes `leaveOut:` slice offsets, so a test can make the reads in a slice fail.

### Checks (2026-12-04)

- **Each `MRUtilities` function the windows call** (loyalty, life index, the three training percentages, date, age, money, lifespan, breed, breed name, and the ten tech names) was given a `null` test first, which failed to build, then the `int?` change that passes it. A function with several inputs is tested with each input `null` in turn. Life index's `null` color is `SystemColors.Control`.
- **`GameReader`:** with the potential slice left out of the fake, `Potential` is `null`, and seriousness and guts rate, read just before and after it, keep their values (55 and 16). With the date-and-money slice left out, all five `GameData` fields are `null`. The fake can't reproduce the old shared-buffer bug in `Win32GameMemory` itself; the hand check covers that.
- **The stat total** uses the sum of the six `int?` stats, which C# makes `null` if any of them is `null`.
- **`BlankAllData` now uses a flag** to know whether it has already blanked the window. It used to check whether Life showed `---`, but a failed Life read shows `---` too, and then losing the game would have left every other field showing its last value.
- **For the hand check:** the Training Calculator now shows `---` for up to a second after it opens, until its first update. Before, it showed `0 %` and Dino's tech names, from an all-zero monster it hadn't read. After the first update it shows the same values as before.
- `dotnet build` shows 0 warnings, and `dotnet test` runs 139 tests, all passing. The golden file and the fixtures are unchanged.

### Hand checks (2026-12-04)

With the game running (a Henger/Gali on the ranch), each viewer was started, its Training button pressed, and then every control's text in both windows was read through Windows UI Automation and each window captured as an image.

- **No failure: the same as before this ticket.** The viewer built from `main` before this ticket and the one built from this branch ran side by side. Every control's text in the main window and the Training Calculator was identical, and the images matched, life index's color included.
- **Failed reads: `---` for the field and what it computes, and nothing else.** A probe of the game's memory found that reads 0x10000000 past the module base fail, while bytes just past the image's end still read. Three offsets were pointed there, temporarily and not committed:
  - **Life:** Life, the stat total, and both Alta Vista chances show `---`, in the embedded training panel and the Training Calculator, with no `%`.
  - **Stress:** Stress and life index show `---`, life index on the blank background in place of green.
  - **Main breed:** breed, breed name, and all ten tech names show `---`.
  - Every other control kept the value it had without the failure, including Fear, Loyalty, and the other eight chances.
- The offsets were put back and the viewer rebuilt. `dotnet test` still passes all 139 tests.
