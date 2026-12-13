# 04: Close the process handle and use `nint` addresses

Status: resolved

Blocked by: 01

Parent: [spec](../spec.md)

## What to build

Stop leaking a handle on each game restart, and stop addresses from overflowing `int`.

- **Keep `PROCESS_ALL_ACCESS` and the `WriteProcessMemory` import.** The write capability is kept on purpose for later features. Say so in a comment beside them, so no one removes them as unused.
- **Close the handle** with `CloseHandle` when the game is no longer found and when the viewer closes.
  - `Win32GameMemory` becomes `IDisposable`, and `MonsterDataDisplay` disposes it when it closes.
- **`nint` addresses:** the module base (no `(int)` cast), and the address parameter of both `ReadProcessMemory` and `WriteProcessMemory`. Check the other parameters against the Win32 signatures while there, so the declarations are right for a 64-bit exe.

## Acceptance criteria

- [x] `dotnet build` shows no warnings and `dotnet test` passes.
- [x] No `int` holds an address or is declared as one in the Win32 imports.
- [x] `PROCESS_ALL_ACCESS` and `WriteProcessMemory` are still there, with a comment saying why.
- [x] By hand: with the viewer open, close and restart the game 5 times. The viewer's Handles count in Task Manager's Details tab doesn't grow with each restart. Record the counts in Comments.
- [x] By hand, with the game running: the viewer shows the monster's values as before.

## User stories covered

3, 5

## Comments

### Decisions (2026-12-13)

- **`IGameMemory` extends `IDisposable`,** not only `Win32GameMemory`, because the main window holds its memory as an `IGameMemory`. The alternative, a cast to `IDisposable` in the window, would hide that the memory has to be released. `FakeGameMemory` gets an empty `Dispose`.
- **The sizes and byte counts of both memory calls are `nuint`.** They're `SIZE_T`, 8 bytes in a 64-bit exe. The byte count was a `ref int`, so each read wrote 8 bytes into a 4-byte variable. `DWORD` and `BOOL` parameters stay `int` and `bool`, which match.
- **No new unit tests.** `Win32GameMemory` sits below the tested seam and needs a real process, so the checks below cover it.

### Checks (2026-12-13)

- `dotnet build` shows 0 warnings, and `dotnet test` runs 139 tests, all passing.
- **With a stand-in for the game, not the game itself:** a throwaway process named `MF`, not committed, that loads above 2 GB (at `0x7FF7D9A40000`) and holds the test fixtures at their offsets. With one viewer open, the stand-in was closed and started again 5 times. The viewer's handle count after each close, with the count after the first close as the start:

  | Viewer | Start | 1 | 2 | 3 | 4 | 5 |
  | --- | --- | --- | --- | --- | --- | --- |
  | Before this ticket | 607 | 608 | 609 | 610 | 611 | 612 |
  | After this ticket | 597 | 597 | 597 | 597 | 597 | 597 |

- **A base above 2 GB:** the viewer from before this ticket showed "Detected; Running" with every field `---`, since the cast to `int` cut the address short without throwing. (The spec expected "Not Detected".) The new one showed the fixtures' values, such as Henger / Gali and Life 300.
- **Closing the viewer** after the stand-in had closed ended it normally, with exit code 0.

### Hand checks (2026-12-13)

With the game itself running, a Henger/Gali on the ranch:

- **The values are the same as before this ticket.** The viewer built from `main` before this ticket and the one built from this branch ran side by side. The text of all 139 controls in the main window and the Training Calculator, read through Windows UI Automation, was identical.
- **The handle count doesn't grow with each restart.** With one viewer open, the game was closed through its window and its exe started again, 5 times. The counts are the process's handle count, the number Task Manager's Details tab shows:

  | | Start | 1 | 2 | 3 | 4 | 5 |
  | --- | --- | --- | --- | --- | --- | --- |
  | Game running | 599 | 600 | 601 | 593 | 589 | 595 |
  | Game closed | 599 | 599 | 600 | 592 | 588 | 594 |

  Every close after a restart gives back one handle, the game's. The rest of the movement goes both ways, and the viewer ended 5 below where it started.
- The viewer showed "Not Detected" after each close and "Detected; Running" after each restart.
