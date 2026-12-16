# Improvements: training fixes, lookups as tables, a name audit, the art's source, file headers, and window layout tests

Status: ready-for-agent

## Problem Statement

The embedded training panel stops updating for good once it's been hidden for more than about a second, even after it's shown again. The main window counts ticks to update the panel once a second, and the counter only resets while the panel is visible, so it runs past the one value that triggers an update.

The Training Calculator has smaller problems of its own:

- **Its timer outlives it.** It runs its own once-a-second timer, which nothing stops when the window closes, so each open and close leaves one running.
- **Its tech chances can be typed over,** as can the embedded training panel's. Every other box in the viewer is read-only.
- **It looks unfinished.** Its title bar says "TrainingCalculator", it shows the generic Windows Forms icon, and its column headings ("Level 1", "L 2 / Sp") differ from the embedded training panel's ("L1", "L2 / S") for the same columns.
- **The Training button does nothing while it's open,** even when it's hidden behind another window.
- **It can open off the bottom of the screen** when the main window is low.

The same ten lines that work out the tech chances are in both windows.

Players also see the word "TODO" as the tooltip on Fame, the monster and player names, and the stat gains.

The breed and tech names are nested `switch` statements over every breed, about 2,700 of `MRUtilities`' 3,050 lines, which makes them hard to check. No one has checked them against the game. For sub breeds 20–22 the viewer's two breed fields disagree: Breed shows "Dino / ???" while Breed Name shows "Geisha". The life index tooltip is a hand-typed copy of the chart in the code that works out the life index, kept in step only by a comment.

The tech images and the Holly icon come from the game's files and belong to Koei Tecmo, but nothing says so, and the repo's GPL-3.0 license reads as covering them.

Four hand-written source files have no header saying what they're for, and one header describes the code it replaced rather than what it does.

Nothing checks the windows' layout. A change can cut off text or overlap controls at a display scaling above 100%, and only a person opening each window would see it.

## Solution

Drop both throttles: the embedded training panel updates on every tick, and the main window's update redraws the Training Calculator, which loses its timer. Work out the tech chances once, in a pure function the active monster's data exposes. Make the tech chance boxes read-only, and tidy the Training Calculator: its title, icon, and column headings, the Training button bringing it to the front, and opening where it fits on screen. Remove the placeholder tooltips.

Rewrite the breed names, tech names, and life index bands as tables, proven unchanged by the existing golden file. Then audit the names against the game's own text and fix them as edits to the tables.

Say where the art came from and that the license doesn't cover it. Add the missing file headers. Add tests that build every window state off screen at three font scalings, check the layout, and save a picture of each.

## User Stories

1. As a player, I want the embedded training panel to keep updating after I hide and show it again, so that its tech chances are never stale.
2. As a player, I want the Training Calculator and the embedded training panel to show the same tech chances at the same moment, so that I never wonder which one is right.
3. As a player who opens and closes the Training Calculator often, I want each close to leave nothing running, so that a long session doesn't slow down.
4. As a player, I want the tech chance boxes to be read-only, so that I can't type over a value by accident.
5. As a player, I want the Training Calculator to have a proper title and the viewer's icon, so that I can tell it apart in the taskbar.
6. As a player who minimizes the main window, I want the Training Calculator to stay open and updating on its own, so that I can keep just the part I use.
7. As a player who lost the Training Calculator behind the game, I want the Training button to bring it back to the front, so that I don't have to hunt for it.
8. As a player with the main window low on the screen, I want the Training Calculator to open where I can see all of it, so that I don't have to drag it into view.
9. As a player, I want the same column headings in both training views, so that I can read one as easily as the other.
10. As a player, I want no tooltip that says "TODO", so that the viewer doesn't look unfinished.
11. As a player, I want the tech and breed names to match the game, so that I can trust what the viewer tells me.
12. As a player with a special sub breed, I want both breed fields to agree, so that I'm not shown "???" for a breed the viewer can name.
13. As a contributor, I want the breed and tech names as tables, so that I can check and fix a name without reading a `switch`.
14. As a contributor, I want the life index tooltip built from the same table as the calculation, so that the two can't drift apart.
15. As anyone reading the repo, I want to know where the art came from and that the license doesn't cover it, so that I don't reuse it thinking the license covers it.
16. As a contributor, I want a header on every hand-written file, so that I know what it's for before reading it.
17. As a contributor or agent, I want every window state's layout checked and pictured on each test run, so that I can change the UI without opening each window by hand.

## Implementation Decisions

### One update path for the training views

- **The embedded training panel updates on every 250 ms tick,** like every other field, whether or not it's visible. The tick counter goes away. Working out ten tech chances is a few additions, so the once-a-second throttle saved nothing, and updating while hidden means the panel is current the moment it's shown.
- **The Training Calculator has no timer.** The main window already hands it the active monster's data on every tick, and that call now redraws it at once: its tech chances and its tech names.
  - Rejected: **keep both throttles,** fixing the counter and stopping the timer on close. Two clocks to reason about, for no gain.
- **Until its first update,** the Training Calculator shows `---` everywhere, as today.

### Tech chances

- **`TechChances`,** an immutable record in its own file, holds the ten formatted tech chances, one per training location and level: Alta Vista level 1 and 2, Salem, Reno, Tonga level 1 and 2, Hartville level 1 and 2, and Barees level 1 and 2. Each is a string ready to show, such as `42 %` or `---`.
- **`TechChances.For(ActiveMonsterData)`,** a pure function, works them out with `MRUtilities`' existing percentage and formatting functions, which keep their rule that a failed input gives `---`.
- **`ActiveMonsterData` gets a get-only `TechChances` property** that calls `TechChances.For(this)`. Nothing is stored, so the record still holds only what the game's memory holds, and the windows just copy `monster.TechChances`' values into their boxes.
  - Rejected: **tech chances stored on `ActiveMonsterData`.** The record would mix what was read with what the viewer works out from it, and `GameReader` would fill values that aren't in memory.
  - Rejected: **a shared `UserControl`** placed in both windows. It removes the duplicated boxes as well as the duplicated code, but means redoing both layouts, and the Training Calculator's grid also has tech names that the embedded training panel doesn't.

### The Training Calculator and the tech chance boxes

- **All 20 tech chance boxes are read-only,** ten in each training view.
- **Title bar: "Training Calculator".**
- **Column headings: "L1" and "L2 / S"** in both views, the embedded training panel's shorter wording, since it has less room.
- **The viewer's Holly icon.** The main window passes its own icon when it creates the Training Calculator, so no second copy is embedded.
- **It stays independent of the main window,** with its own taskbar button. Minimizing the main window leaves it open, and the main window's timers keep running while minimized, so it keeps updating.
  - Rejected: **an owned window** (`Show(this)`). It would stay above the main window and need no taskbar button, but it would hide whenever the main window is minimized.
- **The Training button brings an open Training Calculator to the front,** restoring it first if it's minimized.

### Opening on screen

- **Kept only if the repo owner likes it on review,** so it's a ticket of its own that can be dropped as one commit, and it stays small: one function, about ten lines, that touches nothing else.
- **Where it opens,** within the working area (the screen minus the taskbar) of the screen the main window is on:
  1. Just below the main window, as today, if it fits.
  2. Otherwise just above the main window, if it fits.
  3. Otherwise as far down as it fits.
- **Only when it opens.** Bringing an open Training Calculator to the front doesn't move it.
- **The `TODO` about opening off screen goes** with this ticket. If the ticket is dropped, the `TODO` stays.

### Tooltips

- **The "TODO" tooltips go.** They sit on fields the viewer can't fill yet: the stat gains, the monster and player names, and fame. Those fields get no tooltip until they show a value.
- **The `TODO` comments about tooltips go too,** in both windows. This spec adds no new tooltips.

### Lookups as tables

- **Plain C# tables in `MRUtilities`:**
  - Breed names, keyed by main breed and sub breed.
  - Tech names: one row of ten for each main breed, one per tech slot (Hit1, Hit2, Heavy1, Heavy2, Wither1, Wither2, Ranged1, Ranged2, Special1, and Special2).
  - The life index bands: each band's range, weeks lost, and color.
  - Rejected: **a data file** (CSV or JSON). It would add parsing and a way to fail at startup, for no gain in a single exe.
  - Rejected: **new classes for the lookups.** The file drops from about 3,050 lines to a few hundred, so there's nothing left to split.
- **The public functions keep their names and signatures,** so their callers and the golden-file test don't change.
- **Every value returns what it returns today,** including the placeholders (`??`, `?`, `???`, and `N / A`) and values outside 0–22. A `switch` falls through to its placeholder for a value it doesn't know, but an array would throw, so tests pin the out-of-range values first (see Testing Decisions).
- **The life index tooltip is built from the bands table,** and the comment asking to keep it in step with the calculation goes. The tooltip's text stays as it is today.

### Name audit

- **The DX game's own text is the source of truth.** The game's English text is in its `MF/BIN/*_MSG_EN.BIN` and `PRG_DAT_EN.BIN` files, inside its encrypted `data.bin`, in the game's own text encoding.
  1. **First, a throwaway script decodes those files** with the character table from `FormatGameText` on the `name-fields` branch, and looks for the tech and breed names. The script isn't committed, and neither the extracted files nor `data.bin`'s password go in the repo.
  2. **If the names aren't readily there,** the audit goes on in rounds: the agent lists what it needs confirmed, the repo owner looks each one up on LegendCup and answers, and the agent asks the next round.
  - **No memory analysis** for the audit.
- **What it checks:**
  - Every tech name for every main breed, with its spelling and its (P) or (I) mark for a POW or INT tech.
  - Which training location and level teaches each tech slot, such as Alta Vista level 1 teaching Heavy1.
  - Every breed name's spelling, for every main and sub breed pair the game has. Which pairs it has is already settled: the game's own monster table has 231, every one has a name, and only the others give `??` or `???`.
  - What sub breeds 20–22 are, and how the Breed field should show them in place of `???`. In the code they're `Unk1`–`Unk3`.
- **Fixes come after the tables, as edits to the table data.** Each fix updates the golden file in the same commit, so the rewrite proves it changed nothing and each name fix is a change you can see on its own. The ticket's Comments record the source of each fix.

### Where the art came from

- **`art/README.md`** says that the tech images and `HollyIcon.ico` come from Monster Rancher 1 DX's game files, that they belong to Koei Tecmo, and that the repo's license doesn't cover them.
- **A note at the end of `LICENSE`** says that the files in `art/` aren't covered by it, and points to `art/README.md`. Without it, the license claims a grant the repo owner can't give.
- **The README's "Not affiliated" section** says the same in one line beside its sentence about the code's license, since that's where a player reads about licensing.
- **The art stays embedded,** as already decided, for a later feature.

### File headers

- **A header on each hand-written source file without one:** `MRUtilities.cs`, `MonsterDataDisplay.cs`, `TrainingCalculator.cs`, and `Program.cs`. Each says what the file is for.
- **The viewer's csproj gets a comment at the top** saying what it builds, as the test project's has.
- **`Win32GameMemory.cs`' header is rewritten** to say what the class does, not what code it replaced or where its address map went.
- **The `*.Designer.cs` files get none.** The Windows Forms designer rewrites them and would drop a header.
- **New files from this spec,** such as `TechChances.cs` and the layout tests, get their headers when they're written.

### Window layout tests

- **`WindowLayoutTests.cs` in the test project** builds every window state, filled from the fixtures through `FakeGameMemory`:
  - The main window with the embedded training panel shown.
  - The main window with the embedded training panel hidden.
  - The main window with the update notice.
  - The Training Calculator.
  - The About box.
- **At 100%, 125%, and 150% font scaling** it checks that:
  - No text is cut off.
  - No sibling controls overlap.
  - Everything fits inside its window.
- **It saves a PNG of each state at each scaling** to the test output, and a `CLAUDE.md` line points agents to them.
- **It runs with every `dotnet test`.**
- **Font scaling only approximates Windows' display scaling,** so the by-hand check before a release stays.
- **The ticket starts by confirming that the windows can be drawn without being shown,** so that the main window's startup update check doesn't run in tests, and nothing appears on the desktop. That exploration shows no window and doesn't run the viewer unattended. If a window can't be drawn without showing it or without running the update check, the ticket stops and asks.
- **The update notice state needs a way in** that doesn't go through the network. A small internal method that shows the notice for a given version, which the startup check also calls, is enough.
- **Each problem the first run finds gets a fix or a named exception.** A named exception is listed in the test with the reason it's accepted.

### Order

The tickets go in this order: the training view fixes, the lookups as tables, the name audit, opening on screen, where the art came from, the file headers, and the window layout tests. The training view fixes go first because players see that bug. The layout tests go last, so they pin the finished layout rather than one about to change.

## Testing Decisions

- **`TechChances.For` gets its own tests.** Each of the ten chances reads the right stat and level. The test gives each stat a different value, so a chance that reads the wrong stat gets the wrong number. A failed spoil, fear, or stat read gives `---` in every chance that uses it.
- **Before the tables replace the `switch`es,** tests pin what each lookup returns today for values outside 0–22, such as -1, 23, and 255, alongside the golden file, which covers 0–22.
- **The golden file must still match byte for byte after the table rewrite.** It changes only in the audit's fixes.
- **A test pins the life index tooltip's text** to today's, so building it from the table changes nothing a player sees.
- **The window layout tests are the check for the UI tickets.** Until they exist, each UI ticket gets a by-hand check in the running viewer, recorded in its Comments, covering only what that ticket changed.
- **Opening on screen:** its placement function gets tests for its three cases, with made-up rectangles and no window. The repo owner checks it by hand with the main window near the bottom of the screen and near the top, then decides whether to keep it.

## Out of Scope

- **An ADR about keeping the game's art.** It's written with the feature that uses the tech images, along with whether to load them from the player's own game install instead.
- **Renaming the tech image files** after their techs.
- **Renaming the window's labels.** The labels the code refers to are renamed in a commit of their own on `main` before this spec's branch, and the static captions keep their names.
- **New tooltips,** for the Training Calculator or for fields that show a value today.
- **Thousands separators on money.** The game shows none.
- **Showing the techs a monster has learned,** fame, stat gains, life type, or any other new field.
- **The whole-codebase review:** crashes, exceptions in timers and async handlers, long-session leaks, and Win32 error handling belong to the audit spec that follows.
- **Anything new.** This list is fixed now that the spec is written; a new improvement gets its own spec.
