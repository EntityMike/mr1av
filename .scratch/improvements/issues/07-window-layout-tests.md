# 07: Check every window's layout in tests, and picture each state

Status: resolved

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

- [x] The Comments record how the windows are drawn without being shown, and why the update check doesn't run.
- [x] `dotnet test` runs the layout tests, and they pass.
- [x] A test run leaves 15 PNGs in the folder `CLAUDE.md` names.
- [x] Every problem the first run found is fixed or listed as a named exception with its reason.
- [x] `dotnet build` shows no warnings.
- [x] By hand: during `dotnet test`, no window or dialog appears on the desktop.
- [x] By hand: the 150% PNG of the main window looks like the running viewer at 150% display scaling, apart from what font scaling can't copy.

## User stories covered

17

## Comments

### Exploration: drawing the windows without showing them (2026-12-17)

Done with a throwaway test that built the main window from `FakeGameMemory` and drew it to a bitmap. Nothing was shown, and the viewer wasn't run.

- **`DrawToBitmap` draws a window that's never shown.** It creates the window's handle without the `WS_VISIBLE` style, so the window stays off the desktop: `Visible` and `IsWindowVisible` were both false after drawing.
- **The update check doesn't run, because `Load` never fires.** Windows Forms raises `Load` only when a window is first made visible, and creating its handle doesn't do that. A `Load` handler added in the test never ran.
- **Each child control's handle has to be created first,** or the picture shows only the window's frame. `DrawToBitmap` creates the window's own handle but not its children's, and a child without a handle isn't drawn.
- **Visual styles must be turned on in the test process,** as the viewer's startup does. Without them, controls draw in the old classic look, and the text boxes draw blank.
- **The timers never tick.** The main window starts its scan timer when it's built, but a Windows Forms timer ticks only through a message loop, and nothing in a test runs one.
- **Threading:** building and drawing a window worked on the test runner's default (MTA) threads too, but Windows Forms ties each window to the thread that made it and installs its own synchronization context on that thread. Running each test on its own STA thread, with MSTest's `[STATestClass]`, keeps that off the runner's shared threads, and matches the viewer's `[STAThread]`.
- **A child's own visibility has to come from its window style.** `Visible` is false for every control in a window that isn't shown, so it can't tell a hidden control from a shown one.
- **The title bar draws in the plain style** Windows uses for a window that's never been shown, not the Windows 11 one.

### Decisions (2026-12-17)

- **Like the viewer's startup, the tests turn on visual styles and turn off GDI+ text measuring** before any window exists. With GDI+, a caption label measured 21 px tall instead of 15, and every caption overlapped the box below it even at 100%. The startup's third setting, per-monitor DPI awareness, stays off, so 100% is 100% on any display.
- **A window gets its handle before its fonts grow.** Without one, Windows Forms doesn't rescale the window for its new font: only AutoSize labels grew. With one, the font widths match those the dotnet-10 spec measured for display scaling: 8 px at 125% and 10 px at 150%.
- **Fonts a control sets for itself grow too,** such as the bold headings, as they do under display scaling.
- **How text is measured, by kind of control:**
  - **Labels and checkboxes:** their preferred size, which is what AutoSize gives them.
  - **Buttons:** their text plus the 4 px frame Windows Forms draws inside a button. A button's preferred size adds padding a standard button lacks: "OK" would need 28 px of height in the usual 23.
  - **One-line text boxes:** width only, against the client area. Windows Forms sets their height from the font, 1 px short of their preferred height at 150%.
  - **Group boxes:** the caption, inset 8 px from each side.
- **Problems name their window,** since both windows have controls called `label15` and `label16`.
- **The PNG encoder is looked up once.** Saving with `ImageFormat.Png` looks it up on every save, and with the tests running in parallel, one of the first four runs threw.

### The first run's findings (2026-12-17)

At 100%, nothing. At 125% and 150%:

- **Fixed: "Game State" ran into its box,** about 5 px of text at 125%. The caption moved 10 px left.
- **Fixed: "Ranged1" in the Training Calculator reached the box beside it.** The label sits above the box, so its background also covered the box's left border. The "L2 / S" half of the window (its heading, the six boxes, the second Tech Name column, and the second Type column) moved 8 px right, and the window grew 8 px wider. The first tech-name column left no room to move the Type column left instead.
- **Named exceptions,** where only a label's blank padding overlaps:
  - The Potential and Seriousness captions overlap by up to 4 px, and their text stays at least 5 px apart.
  - The Seriousness and Guts Rate captions overlap by up to 2 px, and their text stays at least 7 px apart.
  - At 125% with the embedded training panel shown, 1 px of the Lifespan caption's padding passes the window's right edge, and its text stays inside.

### Checks (2026-12-17)

- `dotnet build` shows 0 warnings, and `dotnet test` runs 200 tests, all passing, the 15 layout tests among them. Six more runs of the whole suite all passed.
- A test run leaves 15 PNGs in `AdvancedViewer.Tests/bin/Debug/net10.0-windows/WindowLayouts/`, where `CLAUDE.md` says.
- **By hand, by the repo owner:** no window or dialog appeared on the desktop during `dotnet test`, and the 150% PNG of the main window looks like the running viewer at 150% display scaling, apart from what font scaling can't copy.
