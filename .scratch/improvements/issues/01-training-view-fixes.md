# 01: One update path for the training views, and tidy the Training Calculator

Status: ready-for-agent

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

- [ ] `dotnet build` shows no warnings, and `dotnet test` passes with the new tests.
- [ ] The main window has no tick counter, and `TrainingCalculator` has no `Timer`.
- [ ] The ten tech chance calculations appear only in `TechChances.For`.
- [ ] Neither window sets a tooltip to "TODO".
- [ ] By hand, with the game running: hide the embedded training panel, let a week or more pass in the game, and show it again. Its tech chances match the Training Calculator's.
- [ ] By hand: the tech chance boxes in both views can't be typed in.
- [ ] By hand: the Training Calculator's title bar reads "Training Calculator", and its title bar and taskbar button show the Holly icon.
- [ ] By hand: with the Training Calculator minimized, and again with it behind another window, the Training button brings it to the front.
- [ ] By hand: with the main window minimized, the Training Calculator stays open and its values keep updating.
- [ ] By hand: both views' column headings read "L1" and "L2 / S".

## User stories covered

1, 2, 3, 4, 5, 6, 7, 9, 10

## Comments
