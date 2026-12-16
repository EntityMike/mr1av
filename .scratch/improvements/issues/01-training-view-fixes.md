# 01: One update path for the training views, and tidy the Training Calculator

Status: resolved

Parent: [spec](../spec.md)

## What to build

Fix the embedded training panel that stops updating, give both training views one source for their tech chances, and tidy the Training Calculator.

- **`TechChances`,** an immutable record in its own file, `TechChances.cs`, with a header:
  - Ten string properties, each a formatted tech chance ready to show, such as `42 %` or `---`: `AltaVista1`, `AltaVista2`, `Salem`, `Reno`, `Tonga1`, `Tonga2`, `Hartville1`, `Hartville2`, `Barees1`, and `Barees2`.
  - `TechChances.For(ActiveMonsterData)`, a pure function, fills them with `MRUtilities`' existing percentage and formatting functions, exactly as the two windows do today: Alta Vista from LIF, Salem from POW, Reno from DEF, Tonga from SKI, Hartville from SPD, and Barees from INT, with Salem and Reno as special techs.
  - `ActiveMonsterData` gets a get-only `TechChances` property that returns `TechChances.For(this)`. Nothing is stored on the record.
- **The main window:**
  - The tick counter and its comment go. The embedded training panel's ten boxes are filled from `monster.TechChances` on every update tick, whether or not the panel is visible.
  - The Training button brings an open Training Calculator to the front, restoring it first if it's minimized. Leave the `TODO` about opening off screen: ticket 04 handles it.
  - It passes its own icon to the Training Calculator when it creates it.
- **The Training Calculator:**
  - Its timer and tick handler go. `UpdateActiveMonster` redraws it at once: its ten tech chances from `monster.TechChances`, and its ten tech names. Until the first update it shows `---` everywhere, as today.
  - Its title bar reads "Training Calculator".
  - It shows the main window's icon, taken from the constructor. It keeps its own taskbar button and stays independent of the main window: don't show it as an owned window.
  - Its column headings read "L1" and "L2 / S", replacing "Level 1" and "L 2 / Sp", to match the embedded training panel.
- **Read-only:** all 20 tech chance boxes, ten in each training view. Like the viewer's other read-only boxes with no color of their own, they'll show the gray read-only background.
- **Tooltips:** remove the "TODO" tooltips (the stat gains, the monster and player names, and fame) and the `TODO` comments about adding tooltips in both windows. Add no new tooltips.
- **Tests:** `TechChancesTests`:
  - Each of the ten chances reads the right stat at the right level. Give each stat a different value, so a chance reading the wrong stat or level gets the wrong number.
  - A failed spoil or fear read gives `---` in all ten. A failed read of one stat gives `---` in only the chances for that stat's location.

## Acceptance criteria

- [x] `dotnet build` shows no warnings, and `dotnet test` passes with the new tests.
- [x] The main window has no tick counter, and `TrainingCalculator` has no `Timer`.
- [x] The ten tech chance calculations appear only in `TechChances.For`.
- [x] Neither window sets a tooltip to "TODO".
- [x] By hand, with the game running: hide the embedded training panel, let a week or more pass in the game, and show it again. Its tech chances match the Training Calculator's.
- [x] By hand: the tech chance boxes in both views can't be typed in.
- [x] By hand: the Training Calculator's title bar reads "Training Calculator", and its title bar and taskbar button show the Holly icon.
- [x] By hand: with the Training Calculator minimized, and again with it behind another window, the Training button brings it to the front.
- [x] By hand: with the main window minimized, the Training Calculator stays open and its values keep updating.
- [x] By hand: both views' column headings read "L1" and "L2 / S".

## User stories covered

1, 2, 3, 4, 5, 6, 7, 9, 10

## Comments

### Decisions (2026-12-16)

- **The Training Calculator's constructor feeds it an empty `ActiveMonsterData`** through `UpdateActiveMonster`, so it shows `---` until the first update through the same redraw as every later one.
- **The Training button uses `Activate`** after restoring a minimized window. The click has just put the viewer in the foreground, so Windows lets it raise its other window.
- **No test tells the special chances from level 2.** `CalculateSpecialPercentage` is level 2 by definition, so they can't differ.

### Checks (2026-12-16)

- `dotnet build` shows 0 warnings, and `dotnet test` runs 163 tests, all passing.
- The main window has no tick counter, and `TrainingCalculator` has no `Timer`.
- The level 1, level 2, and special percentage functions are called only in `TechChances.cs`.
- No `"TODO"` string is left in the viewer's code.
- **In the running viewer, with the game running:**
  - Both views' column headings read "L1" and "L2 / S", and both show the same ten tech chances.
  - All 20 tech chance boxes report read-only and show the gray background. In both views, selecting a box's text and typing left the text there and still selected.
  - The Training Calculator's title bar reads "Training Calculator" and shows the Holly icon. It has no owner window and is an app window, so it has its own taskbar button. Its big icon, the one the taskbar shows, is the main window's, pixel for pixel.
  - With the Training Calculator minimized, the Training button restored it and made it the active window. With it behind the game, the Training button brought it in front.
  - With the main window minimized, the Training Calculator stayed open, and a dummy value written into three of its boxes was replaced within 0.6 s, so it keeps updating.
- **The hidden embedded training panel, checked without a game week:** the game ignores synthetic input, so a week couldn't be made to pass. Instead, with the panel hidden and the main window minimized, a dummy value written into all ten of its boxes was replaced within 0.6 s. Before this ticket, a panel hidden for more than about a second never updated again. The repo owner accepted this check in place of a game week.
