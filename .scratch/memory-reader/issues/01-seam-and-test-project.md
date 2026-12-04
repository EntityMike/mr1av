# 01: Put a testable seam between the viewer and the game's memory

Status: resolved

Parent: [spec](../spec.md)

## What to build

Split `MRProcessWrapper` into a byte-level seam and a reader above it, and add the test project with tests for the reader. The viewer behaves exactly as before: reads are still unchecked, and the handle, addresses, and scan are unchanged. Later tickets fix those.

- **`IGameMemory`**: find the game, say whether it's attached, and read a number of bytes at an offset from the game's module base. Reads only, no write method.
- **`Win32GameMemory : IGameMemory`**: today's Win32 code from `MRProcessWrapper`, moved unchanged, including the `WriteProcessMemory` import and `PROCESS_ALL_ACCESS`.
- **`GameReader`**: takes an `IGameMemory`, owns the address map (each field's offset and size, from `MRProcessWrapper`), and returns two immutable records per tick:
  - `ActiveMonsterData`: LIF, POW, DEF, SKI, SPD, INT, lifespan, age, fatigue, stress, spoil, fear, seriousness, potential, guts rate, and main and sub breed.
  - `GameData`: money, week, month, and the two year bytes.
  - Plain `int` fields for now; ticket 03 makes them `int?`.
- **Remove `MRProcessWrapper`, `MonsterStats`, and `GameStats`.**
- **No statics:** `Program.cs` creates `Win32GameMemory` and passes it to `MonsterDataDisplay`'s constructor, which builds the `GameReader`. The static `_mrpw`, `_monStats`, and `_gameStats` go away. Make `MonsterDataDisplay` `internal`, since its constructor takes an `internal` type.
- **The Training Calculator** takes `ActiveMonsterData` in place of its 9-element `int[]`.
- **Test project** `AdvancedViewer.Tests/` beside `AdvancedViewer/`, added to the `.slnx`:
  - MSTest, targeting `net10.0-windows`.
  - `InternalsVisibleTo` on the viewer for it.
  - A root `global.json` that only opts `dotnet test` into MSTest's runner (`"test": { "runner": "Microsoft.Testing.Platform" }`), with no `sdk` section.
- **Fixtures:** slices cut from a public copy of a memory snapshot taken with a Henger/Gali as the active monster, each a `.bin` named by its start offset:
  - `0x32A1D0`–`0x32A203`, the stats block
  - `0x32C328`–`0x32C37F`, the profile record through lifespan
  - `0x32C46A`–`0x32C46B`, potential
  - `0x32C508`–`0x32C52B`, the date and money
  - **The public copy:** every monster name in the snapshot is replaced with a fake one, since the fixtures are public. The player name stays. Where a field's neighbouring byte is `00`, so a read of the wrong size would give the same value, change the field or its neighbour to another valid game value that makes the two readings differ.
  - Snapshots live with the memory-snapshot tool, outside this repo; ask the repo owner which one to cut from. Don't commit a whole snapshot.
- **`FakeGameMemory : IGameMemory`** loads the slices and fails any read outside them.
- **Tests for `GameReader`:** each field decodes at the right offset and size. Take the expected values from a hex dump of the public copy, not from the viewer, and record them in this ticket's Comments.
- **CLAUDE.md's Commands:** add the test command, replacing "There are no tests yet."
- Give each new file a short header saying what it's for.

## Acceptance criteria

- [x] `dotnet build` shows no warnings, and `dotnet test` from the repo root runs the tests and they pass.
- [x] `MRProcessWrapper`, `MonsterStats`, `GameStats`, and the static `_mrpw`, `_monStats`, and `_gameStats` are gone.
- [x] `GameReader` has a test for every field it reads, with expected values from a hex dump of the public copy, and main and sub breed read 14 and 8.
- [x] No committed fixture holds a real monster name, and no whole snapshot is committed.
- [x] `global.json` has no `sdk` section.
- [x] By hand, with the game running: the viewer and the Training Calculator show the same values as a build of `main`.

## User stories covered

6

## Comments

### Fixtures and expected values (2026-12-03)

- **The snapshot:** the repo owner left the game running, so the fixtures come from a new snapshot, `reader-fixtures`, taken with the memory-snapshot tool's `snap` command. Its active monster is a Henger/Gali. Right after it, the tool's `peek` command dumped the four fixture ranges from live memory, and the snapshot matched that dump byte for byte.
- **The public copy, `reader-fixtures-public`,** sits beside it, with the memory-snapshot tool. It differs from the snapshot in 98 bytes:
  - **Monster names:** the snapshot's five monster names are now Alpha (the active monster), Bravo, Charlie, Delta, and Fox, padded with the game's `FF` filler where shorter, in 13 places in all. The tool's `strings`, `text`, and `find` commands find no real monster name left, in any encoding. The player name stays, as the repo owner decided.
  - **Another owner's name:** the owner name paired with Fox is now Golf, in case it's a real person's. It's far from the fixture slices, which didn't change.
  - **A sweep for other personal data** found no account name, computer name, email, or user path, as text or UTF-16. The only path is the game developer's build path, inside the game's exe.
  - **Values that make a wrong size show:** LIF 119 to 300, POW 1 to 450, DEF 1 to 600, age 112 to 260, lifespan 252 to 280, and stress 0 to 30. Now reading LIF, POW, DEF, age, or lifespan as 1 byte, or fear as 2 bytes (which takes in stress), gives a different value.
- **Expected values** are read off `xxd` dumps of the fixtures, since the tool's `peek` reads only live memory. The values changed in the public copy are marked with *.

| Field | Offset | Size | Bytes | Value |
|---|---|---|---|---|
| LIF | `0x32A1E6` | 2 | `2C 01` | 300* |
| POW | `0x32A1EA` | 2 | `C2 01` | 450* |
| DEF | `0x32A1EC` | 2 | `58 02` | 600* |
| SKI | `0x32A1EE` | 2 | `04 02` | 516 |
| SPD | `0x32A1F2` | 2 | `34 03` | 820 |
| INT | `0x32A1F4` | 2 | `E7 03` | 999 |
| Lifespan | `0x32C37C` | 2 | `18 01` | 280* |
| Age | `0x32C370` | 2 | `04 01` | 260* |
| Fatigue | `0x32A1D3` | 1 | `00` | 0 |
| Stress | `0x32A1D9` | 1 | `1E` | 30* |
| Spoil | `0x32A1D7` | 1 | `64` | 100 |
| Fear | `0x32A1D8` | 1 | `4C` | 76 |
| Seriousness | `0x32C357` | 1 | `37` | 55 |
| Potential | `0x32C46A` | 2 | `6E 00` | 110 |
| Guts rate | `0x32A1F0` | 1 | `10` | 16 |
| Main breed | `0x32A1FC` | 1 | `0E` | 14 (Henger) |
| Sub breed | `0x32A1FE` | 1 | `08` | 8 (Gali) |
| Money | `0x32C528` | 4 | `FE 03 03 00` | 197630 |
| Week | `0x32C508` | 1 | `01` | 1 |
| Month | `0x32C50C` | 1 | `01` | 1 |
| Year, last 2 digits | `0x32C510` | 1 | `17` | 23 |
| Year, first 2 digits | `0x32C514` | 1 | `10` | 16 |

Before the changes, the tool's own `info` command agreed with the snapshot on LIF, POW, DEF, SKI, SPD, INT, age, lifespan, and money.

### Checks (2026-12-03)

- `dotnet build` shows 0 warnings and 0 errors, and `dotnet test` from the repo root runs 22 tests, all passing.
- **A wrong offset fails:** moving SPD's offset to INT's, and the year's first two digits to the last two, failed exactly those two tests. Then undone.
- **A wrong size fails:** reading LIF, DEF, and age as 1 byte, and fear as 2 bytes, failed exactly those four tests. Then undone.
- **Sizes the tests can't tell apart, and why that's fine:**
  - Guts rate and the two breeds sit in 2-byte slots, and week, month, and the two year bytes in 4-byte slots. The rest of each slot is always `00` for a valid game value, so reading 1, 2, or 4 bytes there gives the same value in any game.
  - Potential is 2 bytes, but its valid range is 1 to 110, so its high byte is always `00` too and a 1-byte read gives the same value in any game. A 4-byte read fails, since the fixture holds only those 2 bytes.
  - Reading LIF or age 4 bytes wide takes in two `00` bytes of an unknown field after them, so it would pass too.
- **`dotnet publish -c Release` from the root** tried to publish the test project too and failed with NETSDK1151, because the viewer publishes self-contained. The test project now sets `IsPublishable` to false, and publishing makes the viewer's exe and nothing else, as before.

### Hand check (2026-12-04)

- With the game running, a build of `main` and a build of this branch ran side by side, each with its Training Calculator open. A script read every text field from both through Windows UI Automation.
- All 131 fields matched: the main window, the embedded training panel, and the Training Calculator, including stats, stat total, lifespan, age, life index, loyalty, breed, money, date, percentages, and tech names.
- The real game showed the values the `peek` dump had: LIF 119, POW 1, DEF 1, SKI 516, SPD 820, INT 999, Henger / Gali.
