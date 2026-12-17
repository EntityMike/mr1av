# 04: Open the Training Calculator where it fits on screen

Status: resolved

Blocked by: 01

Parent: [spec](../spec.md)

## What to build

The Training Calculator always opens just below the main window, even when that runs off the bottom of the screen. Open it where it fits instead.

This is kept only if the repo owner likes it on review. Keep it to one commit that touches nothing else, so it can be dropped whole.

- **One small pure function,** about ten lines, that takes the main window's bounds, the Training Calculator's size, and the working area (the screen minus the taskbar) of the screen the main window is on, and returns where the Training Calculator opens:
  1. Just below the main window, as today, if it fits.
  2. Otherwise just above the main window, if it fits.
  3. Otherwise as far down as it fits.

  Its left edge lines up with the main window's, as today.
- **Only when it opens.** Bringing an open Training Calculator to the front doesn't move it.
- **The `TODO` about opening off screen goes.**
- **Tests** for the function's three cases, with made-up rectangles and no window.

## Acceptance criteria

- [x] The change is one commit, and it changes nothing about the Training Calculator except where it opens.
- [x] `dotnet build` shows no warnings, and `dotnet test` passes with the new tests.
- [x] By hand: with the main window near the bottom of the screen, the Training Calculator opens just above it.
- [x] By hand: with the main window near the top, it opens just below, as before.
- [x] The repo owner has reviewed it and decided to keep it or drop it, recorded in the Comments.

## User stories covered

8

## Comments

### Checks (2026-12-17)

- `dotnet build` shows 0 warnings, and `dotnet test` runs 185 tests, all passing, including the placement function's three cases.
- The change is one commit, and it changes the Training Calculator only in where it opens. The only other change is the glossary's Training Calculator entry, which now says it opens just below the main window when there's room.
- **By hand, by the repo owner:** with the main window near the bottom of the screen, the Training Calculator opened just above it. With the main window near the top, it opened just below, as before.

### Decision (2026-12-17)

- **Kept,** at the repo owner's review.
- **No allowance for screens with different display scalings.** When the Training Calculator opens on a screen whose scaling differs from the primary screen's, Windows rescales it after placing it, so it can land slightly off. The repo owner accepted this, since the window opens fully on one screen in most setups. A code comment notes it.
