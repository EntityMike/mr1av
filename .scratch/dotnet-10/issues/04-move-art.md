# 04: Move the art to a top-level art folder

Status: ready-for-agent

Blocked by: 01

Parent: [spec](../spec.md)

## What to build

Move everything in `AdvancedViewer/Resources/` to `art/` at the repo root, with the techs grouped by main breed.

- With `git mv`, so each file's history follows it:
  - Each `Resources/<Breed>_Techs/` folder to `art/techs/<main breed>/`, in lowercase to match the file names. For example, `Resources/Pixie_Techs/pixie1.png` becomes `art/techs/pixie/pixie1.png`. All 20 folders follow this pattern.
  - `Resources/HollyIcon.ico` to `art/icon/HollyIcon.ico`.
  - `Resources/WarningIcon.png` to `art/WarningIcon.png`.
- Keep every file's name. Renaming the tech images after their techs is a later ticket.
- Update the 241 file paths in `Properties/Resources.resx`. They're relative to `Properties/`, so `..\Resources\Pixie_Techs\pixie1.png` becomes `..\..\art\techs\pixie\pixie1.png`. The resource names (`pixie1`, `WarningIcon`, and so on) stay the same.
- Change `ApplicationIcon` in the csproj to `..\art\icon\HollyIcon.ico`.
- Delete the empty `AdvancedViewer/Resources/` folder.

## Acceptance criteria

- [ ] `dotnet build` passes. A wrong path in `Resources.resx` or the csproj fails the build.
- [ ] `Properties/Resources.Designer.cs` is unchanged.
- [ ] `git status` shows 242 renames, and no added or deleted files.
- [ ] By hand: the exe shows the Holly icon in Explorer.
- [ ] By hand: with the version temporarily set below the latest release, the warning icon appears with the update notice.

## User stories covered

8

## Comments
