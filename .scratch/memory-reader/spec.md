# Memory reader: a testable seam, failed reads, the process handle, and the game scan

Status: ready-for-agent

## Problem Statement

The viewer reads the game's memory through one class, `MRProcessWrapper`, that the main window calls directly, so nothing about how the viewer reads or shows data can be tested without the game running. There are no tests at all.

Reading has bugs a player can see or feel:

- **A failed read shows another field's value.** Small reads share one 4-byte buffer and `ReadProcessMemory`'s result is never checked, so when a read fails the field shows whatever the previous read left in the buffer.
- **Each game restart leaks a process handle.** `OpenProcess` is never matched by `CloseHandle`.
- **The viewer walks every process on the PC 20 times a second.** `GetProcessesByName` runs every 50 ms, attached or not, and the `Process` objects it returns are never disposed.
- **Addresses are `int`.** `(int)MainModule.BaseAddress` throws if the game's base is above 2 GB, and the catch-all around it turns that into "Not Detected". The Win32 declarations also take the address as `int`, which is wrong in a 64-bit exe.

The code also keeps the reader and the values it read in public static mutable fields, and the game scan catches every exception, which hides real errors.

## Solution

Put a byte-level seam between the viewer and the game's memory: an interface that finds the game and reads bytes at an offset from the game's module base. A reader above it owns the address map and hands the main window two immutable records per tick. Tests replace the real memory with a fake that serves slices of a memory snapshot.

Add an MSTest test project, with tests for the reader and characterization tests for `MRUtilities`. Then fix the reading bugs one ticket at a time: failed reads show `---`, the process handle is closed and addresses are `nint`, and the game scan runs once a second only while the game isn't found.

## User Stories

1. As a player, I want a field whose read failed to show `---`, so that I never mistake another field's value for this one.
2. As a player, I want values computed from a failed read to show `---` too, so that loyalty, life index, and training odds are never computed from a wrong input.
3. As a player who restarts the game during a session, I want the viewer to release the game each time it closes, so that a long session doesn't leak handles.
4. As a player, I want the viewer to look for the game only while it hasn't found it, so that it uses no more CPU than it needs.
5. As a player whose game loads above 2 GB, I want the viewer to find the game, so that it doesn't show "Not Detected" while the game is running.
6. As a contributor, I want to test how the viewer reads and shows the game's data without the game running, so that I can change that code safely.
7. As a contributor, I want `MRUtilities`' current behavior pinned by tests, so that the later rewrite of its lookups into tables can show it changed nothing.
8. As a contributor, I want unexpected errors to surface, so that a bug isn't hidden behind "Not Detected".

## Implementation Decisions

### The seam

- **`IGameMemory`, at the byte level.** It finds the game, says whether it's still attached, and reads a number of bytes at an offset from the game's module base. A memory snapshot is already bytes keyed by that offset, so the fake replays one with no translation.
  - Rejected: **one method per field**, like today's `GetMonLife()`. The address map and the byte decoding would then sit inside the real class, and no test could catch a wrong offset or size.
- **`Win32GameMemory`** is the real one: today's Win32 code from `MRProcessWrapper`, moved.
- **Reads only on the interface.** `WriteProcessMemory` stays imported in `Win32GameMemory`, but the interface gets a write method only when a feature needs it.
- **`GameReader`** sits above the seam and owns the address map: each field's offset and size. Once per tick it returns two immutable records:
  - **`ActiveMonsterData`**: the active monster's stats, lifespan, age, fatigue, stress, spoil, fear, seriousness, potential, guts rate, and main and sub breed.
  - **`GameData`**: money and the game date.
  - They replace the `MonsterStats` and `GameStats` structs. "Stats" in the game means the six (LIF, POW, DEF, SKI, SPD, and INT), and those structs hold more than that.
- **No more statics.** `Program.cs` creates `Win32GameMemory` and passes it to the main window's constructor, which builds the `GameReader`. The static `_mrpw`, `_monStats`, and `_gameStats` go away. The main window becomes `internal`, since a `public` constructor can't take an `internal` type.
- **The Training Calculator takes `ActiveMonsterData`** in place of its 9-element `int[]`.

### Failed reads

- **A read fails when `ReadProcessMemory` returns false or reads fewer bytes than asked.** Each read gets its own buffer.
- **The records' fields are `int?`;** `null` means the read failed.
- **Each field shows `---` on its own.** A computed value shows `---` if any of its inputs failed: the stat total, loyalty, life index, training percentages, breed, breed name, and tech names, in both the main window and the Training Calculator.
  - A percentage shows `---` with no `%` after it.
  - Life index shows `---` on the blank background, as when the game isn't found.
- **`MRUtilities` owns that rule:** the functions the windows call take `int?` and return `---` when any input is `null`, so the tests cover it.
  - Rejected: **null checks in the windows.** The rule would then be untested.

### The process handle and addresses

- **The access stays `PROCESS_ALL_ACCESS`, and `WriteProcessMemory` stays imported.** The write capability is kept on purpose for later features, and no one has reported a problem with it. It isn't dead code.
- **The handle is closed** with `CloseHandle` when the game is no longer found and when the viewer closes. `Win32GameMemory` becomes `IDisposable`, and the main window disposes it when it closes.
- **Addresses are `nint`:** the module base, and the address parameter of both `ReadProcessMemory` and `WriteProcessMemory`.

### The game scan

- **While the game isn't found, scan once a second.** That's how long a player waits for "Detected" after starting the game.
- **Once found, stop scanning and watch the game's `Process.HasExited`.** When it has exited, release the game and go back to scanning.
- **Every `Process` that `GetProcessesByName` returns is disposed,** except the one kept while attached, which is disposed on release.
- **If several game processes are running, take the first,** as today.
- **The scan's catch-all narrows to the failures expected** when the game exits partway through a scan or its main module isn't loaded yet. Anything else surfaces in WinForms' error dialog.

### The test project

- **`AdvancedViewer.Tests/`** beside `AdvancedViewer/`, added to the `.slnx`. MSTest, targeting `net10.0-windows`, since life index returns a WinForms `Color`.
- **`InternalsVisibleTo`** gives it the `internal` types. Making them `public` would mean nothing in a single exe except "tests can see it".
- **A `global.json` that only opts into MSTest's runner**, so `dotnet test` works on .NET 10. It pins no SDK, so the reason the .NET 10 spec gave for having no `global.json` (any SDK from 10 up builds the project) still holds.

## Testing Decisions

- **`FakeGameMemory`** serves slices of one memory snapshot, taken with a Henger/Gali as the active monster. A read outside every slice fails, which gives the failed-read tests their case.
- **The slices, not whole snapshots, are committed.** A whole snapshot is about 16 MB of the game's own executable image. The slices cover only what this spec reads:
  - the stats block, `0x32A1D0`–`0x32A203`
  - the profile record through lifespan, `0x32C328`–`0x32C37F`
  - potential, `0x32C46A`–`0x32C46B`
  - the date and money, `0x32C508`–`0x32C52B`
- **The slices come from a public copy of the snapshot,** since they're committed to a public repo:
  - Every monster name in it is replaced with a fake one. The player name stays.
  - Where a field's neighbouring byte is `00`, a read of the wrong size would give the same value, so the copy changes that field or its neighbour to another valid game value that tells the two apart.
- **The expected values come from a hex dump of the public copy,** not from the viewer, so the tests check the reader against something independent. Main breed 14 and sub breed 8 (Henger/Gali) confirm it.
- **The `MRUtilities` tests pin today's behavior,** including oddities such as the month read as hex. Anything that looks wrong is noted in the ticket as a side finding, not fixed here.
- **The breed and tech lookups get a golden-file test:** every output written to text and compared with a committed file that today's code generates once.
- **Each ticket also gets a hand check with the game running,** recorded in its Comments.

## Out of Scope

- The update check's catch-all, which goes when the update check is replaced.
- The monster and player name reads, and the `FormatGameText` test. They come with the branch that adds those names.
- New fields, such as stat gains, fame, or life type.
- A write method on `IGameMemory`.
- Rewriting `MRUtilities`' lookups as tables.
