# 04: Open the Training Calculator where it fits on screen

Status: ready-for-agent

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

- [ ] The change is one commit, and it changes nothing about the Training Calculator except where it opens.
- [ ] `dotnet build` shows no warnings, and `dotnet test` passes with the new tests.
- [ ] By hand: with the main window near the bottom of the screen, the Training Calculator opens just above it.
- [ ] By hand: with the main window near the top, it opens just below, as before.
- [ ] The repo owner has reviewed it and decided to keep it or drop it, recorded in the Comments.

## User stories covered

8

## Comments
