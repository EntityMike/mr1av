# 01: Retarget to .NET 10 and clear the warnings

Status: resolved

Parent: [spec](../spec.md)

## What to build

Move the viewer to .NET 10, fix every build warning, and remove the template leftovers.

- Set `TargetFramework` to `net10.0-windows`.
- Fix the 8 nullable warnings, and any new ones .NET 10 adds, without `!`, `#pragma`, or suppressions in the csproj:
  - `MonsterDataDisplay.cs`: the timer and `FormClosing` handlers take `object sender` where the delegates expect `object? sender`. `_mrpw` and `moveTheseControls` aren't set when the constructor ends. For `_mrpw`, make the smallest change that works.
  - `TrainingCalculator.cs`: the same `object sender` problem on its timer handler.
  - `MRProcessWrapper.cs`: `MainModule` can be null.
- Remove the template leftovers:
  - Unused `using` directives, including `System.Data`, `System.ComponentModel`, and `System.Text` in `TrainingCalculator.cs`, `Microsoft.Win32` in `MRProcessWrapper.cs`, and any the implicit usings already cover.
  - `Properties/Settings.settings`, `Properties/Settings.Designer.cs`, and their entries in the csproj.
  - `ProduceReferenceAssembly`, the 20 `<Folder Include>` lines, and `<Content Include="Resources\HollyIcon.ico" />` in the csproj.
  - The project template's comment in `Program.cs` about where to set DPI settings.
- Keep the Octokit package, `Resources.resx` and its images, `ApplicationIcon`, and `HollyIcon.ico`.
- In CLAUDE.md's Commands, change the exe path to `bin/Debug/net10.0-windows/`.

## Acceptance criteria

- [x] `dotnet build` targets `net10.0-windows` and shows no warnings.
- [x] None of the leftovers listed above remain.
- [x] By hand, with the game running: the viewer attaches and shows the monster's values.
- [x] By hand: with the version temporarily set below the latest release, the update notice still appears.

## User stories covered

1, 6, 7

## Comments

2026-12-03, implementation checks:

- `dotnet build --no-incremental` targets `net10.0-windows`: 0 warnings, 0 errors. Before the fixes it showed exactly the 8 nullable warnings listed above, and no new ones from .NET 10.
- `dotnet format style --diagnostics IDE0005 --verify-no-changes` finds no unnecessary `using` directives. The `using System;` in `Properties/Resources.Designer.cs` stays, since that file is generated from `Resources.resx`.
- The Debug exe starts and shows its window title with the version. The game wasn't running, so the two by-hand checks are still to do.
- `MainModule` being null now goes through the existing catch, which reports the game as not running, so the next scan tries again. It's read before `OpenProcess`, so a retry doesn't leak a process handle.

2026-12-03, by-hand checks:

- With the game running, the viewer attaches and shows the monster's values (checked by the repo owner).
- With `ViewerVersionID` temporarily set to `1.0.0`, the warning icon is showing beside the About button 6 s after start, and it blinks orange-red. The version was then restored to `1.3.0` and not committed.
