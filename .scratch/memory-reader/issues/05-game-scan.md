# 05: Scan for the game once a second, only while it isn't found

Status: ready-for-agent

Blocked by: 04

Parent: [spec](../spec.md)

## What to build

Stop walking every process on the PC 20 times a second.

- **While the game isn't found,** scan once a second (today it's every 50 ms).
- **Once found,** stop scanning. Watch the kept `Process`'s `HasExited`; when it's true, release the game (close the handle, dispose the `Process`), show "Not Detected", and go back to scanning.
- **Dispose every `Process`** that `GetProcessesByName` returns, except the one kept while attached.
- **If several game processes are running,** take the first, as today.
- **Narrow the scan's catch-all** to the exceptions expected when the game exits partway through a scan or its main module isn't loaded yet. Write down in a comment which exception means which. Anything else isn't caught there.
- Blocked by 04 only because both change `Win32GameMemory`.

## Acceptance criteria

- [ ] `dotnet build` shows no warnings and `dotnet test` passes.
- [ ] No scan runs while the game is found.
- [ ] The scan's `catch` names its exceptions; there's no bare `catch`.
- [ ] By hand: with the viewer open, start the game. "Detected" shows within about a second, and the values fill in.
- [ ] By hand: close the game. "Not Detected" shows and the values go back to `---`. Start it again, and the viewer finds it again.
- [ ] By hand: with the viewer open, close and restart the game 5 times. The viewer's Handles count in Task Manager doesn't grow with each restart. Record the counts in Comments.

## User stories covered

4, 8

## Comments
