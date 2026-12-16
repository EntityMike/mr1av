# 07: Check every window's layout in tests, and picture each state

Status: ready-for-agent

Blocked by: 01, 02, 03, 04

Parent: [spec](../spec.md)

## What to build

`WindowLayoutTests.cs` in the test project builds every window state off screen, checks its layout at three font scalings, and saves a picture of each, so UI changes can be checked without opening each window by hand.

- **First, confirm that the windows can be drawn without being shown.** It has to be possible without the main window's `Load` handler running, since that starts the update check, which uses the network, and without anything appearing on the desktop. Also find out what threading Windows Forms needs in the test runner.
  - Exploring this shows no window and doesn't run the viewer unattended. An earlier experiment that did left error dialogs popping up on the repo owner's screen.
  - If a window can't be drawn without being shown, or without the update check running, stop and ask.
  - Record what was found in the Comments before writing the tests.
- **Ways in for the tests,** kept small and `internal`:
  - A method that shows the update notice for a given version. The startup check calls it too, so the notice state needs no network.
  - Whatever it takes to fill the main window from one read of the game without its timers, such as the update tick's body as its own method.
- **The states,** each filled from the fixtures through `FakeGameMemory`:
  - The main window with the embedded training panel shown.
  - The main window with the embedded training panel hidden.
  - The main window with the update notice.
  - The Training Calculator.
  - The About box.
- **At 100%, 125%, and 150% font scaling,** each state is checked for:
  - No text cut off.
  - No sibling controls overlapping.
  - Everything fitting inside its window.
- **A PNG of each state at each scaling,** 15 in all, saved to a folder in the test output.
- **Each problem the first run finds gets a fix or a named exception.** A named exception is listed in the test file with the reason it's accepted.
- **A `CLAUDE.md` line** saying where the PNGs land, so agents look at them after a UI change.
- **It runs with every `dotnet test`.** Font scaling only approximates Windows' display scaling, so the by-hand check before a release stays.

## Acceptance criteria

- [ ] The Comments record how the windows are drawn without being shown, and why the update check doesn't run.
- [ ] `dotnet test` runs the layout tests, and they pass.
- [ ] A test run leaves 15 PNGs in the folder `CLAUDE.md` names.
- [ ] Every problem the first run found is fixed or listed as a named exception with its reason.
- [ ] `dotnet build` shows no warnings.
- [ ] By hand: during `dotnet test`, no window or dialog appears on the desktop.
- [ ] By hand: the 150% PNG of the main window looks like the running viewer at 150% display scaling, apart from what font scaling can't copy.

## User stories covered

17

## Comments
