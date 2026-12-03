# 01: Retarget to .NET 10 and clear the warnings

Status: ready-for-agent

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

- [ ] `dotnet build` targets `net10.0-windows` and shows no warnings.
- [ ] None of the leftovers listed above remain.
- [ ] By hand, with the game running: the viewer attaches and shows the monster's values.
- [ ] By hand: with the version temporarily set below the latest release, the update notice still appears.

## User stories covered

1, 6, 7

## Comments
