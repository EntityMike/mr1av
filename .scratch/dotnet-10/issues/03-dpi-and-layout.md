# 03: Per-monitor DPI and the embedded training panel's shift

Status: resolved

Blocked by: 01

Parent: [spec](../spec.md)

## What to build

Keep the viewer sharp and lined up at any display scaling.

- Set `<ApplicationHighDpiMode>PerMonitorV2</ApplicationHighDpiMode>` in the csproj.
- In `cbEmbedTraining_CheckedChanged`, scale the 170 px shift by the form's current DPI, for example with `LogicalToDeviceUnits`. That way the controls beside the embedded training panel move by the right amount at any scaling, including after the window moves to a monitor with different scaling.
- The window keeps its size when the panel is hidden, as it does today.

## Acceptance criteria

- [x] By hand, at 100% and 150% display scaling: hiding and showing the embedded training panel moves the controls beside it to the same places as at 100%, scaled up.
- [x] By hand, if a second monitor with different scaling is available: after dragging the window there, it's sharp, and hiding and showing the panel still lines up.
- [x] By hand, at 150%: the Training Calculator opens just below the main window.

## User stories covered

3, 4

## Comments

**Implementation (agent):**

- `ApplicationHighDpiMode` is `PerMonitorV2`. The source-generated `ApplicationConfiguration.Initialize()` now calls `Application.SetHighDpiMode(HighDpiMode.PerMonitorV2)`. The build is clean, with 0 warnings.
- The shift is scaled by the form's font factor, `CurrentAutoScaleDimensions.Width / 7`, rather than by `LogicalToDeviceUnits`. The form uses `AutoScaleMode.Font`, so WinForms scales every other control by how much wider the font got, and that isn't the DPI ratio. A simulation of WinForms' font measurement for Segoe UI 9pt gave these widths:

  | Scaling | Font width | Font factor | DPI factor | Shift (font) | Shift (DPI) |
  |---|---|---|---|---|---|
  | 100% | 7 px | 1.000 | 1.00 | 170 | 170 |
  | 125% | 8 px | 1.143 | 1.25 | 194 | 212 |
  | 150% | 10 px | 1.429 | 1.50 | 243 | 255 |
  | 175% | 12 px | 1.714 | 1.75 | 291 | 298 |
  | 200% | 14 px | 2.000 | 2.00 | 340 | 340 |

  With `LogicalToDeviceUnits`, the controls would land 12 px off at 150% and 18 px off at 125%.
- The acceptance criteria need a display at 150% scaling, and the machine used here had only 100% displays, so they were left for checking by hand.

**Checks (user, by hand):** all three acceptance criteria pass, at 100% and 150% scaling and across monitors with different scaling.
