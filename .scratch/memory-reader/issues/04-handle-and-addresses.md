# 04: Close the process handle and use `nint` addresses

Status: ready-for-agent

Blocked by: 01

Parent: [spec](../spec.md)

## What to build

Stop leaking a handle on each game restart, and stop addresses from overflowing `int`.

- **Keep `PROCESS_ALL_ACCESS` and the `WriteProcessMemory` import.** The write capability is kept on purpose for later features. Say so in a comment beside them, so no one removes them as unused.
- **Close the handle** with `CloseHandle` when the game is no longer found and when the viewer closes.
  - `Win32GameMemory` becomes `IDisposable`, and `MonsterDataDisplay` disposes it when it closes.
- **`nint` addresses:** the module base (no `(int)` cast), and the address parameter of both `ReadProcessMemory` and `WriteProcessMemory`. Check the other parameters against the Win32 signatures while there, so the declarations are right for a 64-bit exe.

## Acceptance criteria

- [ ] `dotnet build` shows no warnings and `dotnet test` passes.
- [ ] No `int` holds an address or is declared as one in the Win32 imports.
- [ ] `PROCESS_ALL_ACCESS` and `WriteProcessMemory` are still there, with a comment saying why.
- [ ] By hand: with the viewer open, close and restart the game 5 times. The viewer's Handles count in Task Manager's Details tab doesn't grow with each restart. Record the counts in Comments.
- [ ] By hand, with the game running: the viewer shows the monster's values as before.

## User stories covered

3, 5

## Comments
