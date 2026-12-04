# 01: Put a testable seam between the viewer and the game's memory

Status: ready-for-agent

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
- **Fixtures:** slices cut from a memory snapshot taken with a Henger/Gali as the active monster, each a `.bin` named by its start offset:
  - `0x32A1D0`–`0x32A203`, the stats block
  - `0x32C328`–`0x32C37F`, the profile record through lifespan
  - `0x32C46A`–`0x32C46B`, potential
  - `0x32C508`–`0x32C52B`, the date and money, with the player name's 14 bytes at `0x32C518` overwritten with `0xFF`
  - Snapshots live with the memory-snapshot tool, outside this repo; ask the repo owner which one to cut from. Don't commit a whole snapshot.
- **`FakeGameMemory : IGameMemory`** loads the slices and fails any read outside them.
- **Tests for `GameReader`:** each field decodes at the right offset and size. Take the expected values from the memory-snapshot tool's hex dump of the snapshot, not from the viewer, and record them in this ticket's Comments.
- **CLAUDE.md's Commands:** add the test command, replacing "There are no tests yet."
- Give each new file a short header saying what it's for.

## Acceptance criteria

- [ ] `dotnet build` shows no warnings, and `dotnet test` from the repo root runs the tests and they pass.
- [ ] `MRProcessWrapper`, `MonsterStats`, `GameStats`, and the static `_mrpw`, `_monStats`, and `_gameStats` are gone.
- [ ] `GameReader` has a test for every field it reads, with expected values from the snapshot tool's hex dump, and main and sub breed read 14 and 8.
- [ ] No committed fixture holds a player name, and no whole snapshot is committed.
- [ ] `global.json` has no `sdk` section.
- [ ] By hand, with the game running: the viewer and the Training Calculator show the same values as a build of `main`.

## User stories covered

6

## Comments
