# 03: Show `---` for a failed read and anything computed from it

Status: ready-for-agent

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

- [ ] `dotnet build` shows no warnings and `dotnet test` passes, including every ticket 02 test and the golden file, unchanged.
- [ ] Every `MRUtilities` function the windows call has a `null` test returning `---`.
- [ ] A `GameReader` test shows a failed read gives `null` and doesn't take another field's value.
- [ ] By hand, with the game running: with one field's offset temporarily pointed outside the game's image, that field and everything computed from it show `---` (no `%`), and every other field shows its value. Don't commit that change.
- [ ] By hand, with the game running: with no failure, the viewer and the Training Calculator show the same values as before this ticket.

## User stories covered

1, 2

## Comments
