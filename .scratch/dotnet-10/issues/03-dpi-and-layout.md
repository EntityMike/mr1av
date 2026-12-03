# 03: Per-monitor DPI and the embedded training panel's shift

Status: ready-for-agent

Blocked by: 01

Parent: [spec](../spec.md)

## What to build

Keep the viewer sharp and lined up at any display scaling.

- Set `<ApplicationHighDpiMode>PerMonitorV2</ApplicationHighDpiMode>` in the csproj.
- In `cbEmbedTraining_CheckedChanged`, scale the 170 px shift by the form's current DPI, for example with `LogicalToDeviceUnits`. That way the controls beside the embedded training panel move by the right amount at any scaling, including after the window moves to a monitor with different scaling.
- The window keeps its size when the panel is hidden, as it does today.

## Acceptance criteria

- [ ] By hand, at 100% and 150% display scaling: hiding and showing the embedded training panel moves the controls beside it to the same places as at 100%, scaled up.
- [ ] By hand, if a second monitor with different scaling is available: after dragging the window there, it's sharp, and hiding and showing the panel still lines up.
- [ ] By hand, at 150%: the Training Calculator opens just below the main window.

## User stories covered

3, 4

## Comments
