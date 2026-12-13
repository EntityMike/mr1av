# 05: Scan for the game once a second, only while it isn't found

Status: resolved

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

- [x] `dotnet build` shows no warnings and `dotnet test` passes.
- [x] No scan runs while the game is found.
- [x] The scan's `catch` names its exceptions; there's no bare `catch`.
- [x] By hand: with the viewer open, start the game. "Detected" shows within about a second, and the values fill in.
- [x] By hand: close the game. "Not Detected" shows and the values go back to `---`. Start it again, and the viewer finds it again.
- [x] By hand: with the viewer open, close and restart the game 5 times. The viewer's Handles count in Task Manager doesn't grow with each restart. Record the counts in Comments.

## User stories covered

4, 8

## Comments

### Decisions (2026-12-13)

- **The viewer also scans as its window loads.** The timer's first tick now comes after a second, so a viewer opened while the game is running would otherwise wait that long.
- **One timer does both jobs.** The same one-second tick scans while the game isn't found and checks `HasExited` while it is, so "Not Detected" also shows within about a second.
- **`BlankAllData` no longer blanks the game state box.** It meant to skip that box but compared against a name no control has, so it replaced "Not Detected" with `---` until the next tick. That was 50 ms before and would now be a full second.
- **`BlankAllData` now blanks the embedded training panel too.** It missed the controls inside the panel, which kept the closed game's percentages.
- **A failed `OpenProcess` no longer counts as attached.** The viewer would show "Detected; Running" with every field `---` and, with no scan running, never retry. The open handle is also what keeps Windows from reusing the game's process ID, which `HasExited` relies on.
- **Access denied stays caught.** It's a `Win32Exception` too, thrown when the game runs as administrator and the viewer doesn't. Letting it through would open an error dialog every second.
- **No new unit tests.** `Win32GameMemory` sits below the tested seam and needs a real process, so the checks below cover it.

### Checks (2026-12-13)

- `dotnet build` shows 0 warnings, and `dotnet test` runs 139 tests, all passing.
- **With a stand-in for the game:** a throwaway process named `MF`, not committed, that holds the test fixtures at their offsets.

  | | Before this ticket | After this ticket |
  | --- | --- | --- |
  | Game closes: the state box shows | `---`, then "Not Detected" | "Not Detected" |
  | Game closes: the embedded training panel shows | the old percentages | `---` |
  | Two running, the attached one closes | stays "Detected; Running" | "Not Detected", then "Detected; Running" a second later |

- **Which exceptions `MainModule` really throws:** a probe read it about every 2 ms while the game was started and closed 6 times. It returned null once as the game started, and threw `Win32Exception` 299 once as the game exited. `InvalidOperationException` didn't come up.

### Hand checks (2026-12-13)

With the game itself running:

- **The values are the same as before this ticket.** With a Henger/Gali on the ranch, the viewers from before and after ran side by side, and the text of all 83 controls in the main window was identical.
- **CPU time while attached** went from 234 ms to 47 ms over 20 seconds, with the two side by side.
- **The game was started and closed by hand 6 times with one viewer open.** "Detected" showed 0.3 to 1.0 seconds after each start, and the fields followed the game. "Not Detected" showed within a second of each close, with every value back to `---`.
- **The handle count doesn't grow with each restart.** Start is the first time the game was opened and closed, and the rest are the 5 restarts:

  | | Start | 1 | 2 | 3 | 4 | 5 |
  | --- | --- | --- | --- | --- | --- | --- |
  | Game running | 606 | 600 | 596 | 602 | 582 | 578 |
  | Game closed | 599 | 595 | 601 | 581 | 581 | 578 |
