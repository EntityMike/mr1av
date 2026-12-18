# Changelog

What's changed in each release of MR1 Advanced Viewer, newest first.

## 2.0.0

The biggest update yet: a much smaller download, a sharper window, and a lot of fixes.

### .NET 10 migration

- Updated to .NET 10.
- The .exe is about 50 MB, down from about 132 MB.

### Display scaling

- The viewer stays sharp at any display scaling, including when it's dragged to a monitor with different scaling.
- Fixed: at 125% and 150% scaling, text no longer runs into boxes or gets cut off.
- Fixed: above 100% scaling, the controls beside the embedded training panel stay lined up when it's hidden or shown.

### Names

- Special breeds are marked (Special) instead of ???.
- Fixed: 17 breed names and 6 tech names now match the game's own text.
- Fixed: Monol's third special breed is named Scribble, as it is in the game.

### Training Calculator and the embedded training panel

- The Training Calculator opens just below the main window if it fits there, otherwise just above it, otherwise as low on the screen as it fits. It no longer opens off screen.
- If the Training Calculator is already open, the Training button brings it to the front, and doing so doesn't move it.
- The Training Calculator has its own title, the viewer's icon, and the same column headings as the embedded training panel.
- The chance boxes are set to read-only.
- The embedded training panel keeps updating while it's hidden, so it's up to date as soon as you show it.
- Fixed: tech chances were one percentage point too high.

### Reading the game

- When a value can't be read, its box shows `---` instead of an old value. So does anything worked out from it, such as the stat total, loyalty, life index, and tech chances.
- A value the viewer can't make sense of, such as an unknown breed, shows `???`.
- If Windows refuses access to the game while it's starting, the viewer tries again. Before, it showed Detected with every box `---`.
- The viewer looks for the game once a second instead of 20 times a second, and stops looking once it finds it, so it uses less CPU.
- Fixed: when the game closes, Game State goes back to Not Detected and the embedded training panel clears.
- Fixed: restarting the game while the viewer stayed open left a bit of Windows resources behind each time.
- Fixed: the viewer couldn't read the game if Windows loaded it above 2 GB in memory.

### The window

- The title bar shows the viewer's name and version.
- When a newer release is out, a link above Game State names it and opens its download page. It replaces the blinking icon.
- The About box is now its own window with working links. The old Discord link had expired and has been replaced with an active one.

### Other

- The README is rewritten for players.

### Known issues

- Monster name, player name, fame, and stat gains aren't shown yet. Their fields always show `---`.

## 1.3.0

More about the techs in the Training Calculator.

- Each training location shows the names of the techs it can teach, each ending in (P) for a POW tech or (I) for an INT tech.
- Each training location shows each tech's type, such as Hit1 or Heavy1.
- The embedded training panel is unchanged.
- Fixed: the Training Calculator could be resized.

### Known issues

- Monster name, player name, fame, and stat gains aren't shown yet. Their fields always show `---`.

## 1.2.0

The embedded training panel.

- The Training Calculator's odds can show inside the main window, in the embedded training panel.
- Its checkbox, just left of the Training button, shows or hides it. It's shown at first, and hiding it brings back the smaller layout of earlier versions.
- The Training Calculator still opens from the Training button, and both can be used at once.

## 1.1.0

The Training Calculator.

- The Training button, on the right of the main window, opens it just below the main window.
- For each training location, it shows the chance of learning a new tech, both a level 1 tech and a level 2 or special tech, and the stat the chance is based on.

## 1.0.0

The first release.

- Shows the active monster's breed, age, and stats, along with the hidden stats the game doesn't show, such as fear, stress, and remaining life span.
- Shows the player's money and the game date.
- Game State says whether the viewer has found the game.
- A blinking icon says when a newer release is out, and the "?" button opens the About box.
