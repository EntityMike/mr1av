# 04: Move the art to a top-level art folder

Status: resolved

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

- [x] `dotnet build` passes. A wrong path in `Resources.resx` or the csproj fails the build.
- [x] `Properties/Resources.Designer.cs` is unchanged.
- [x] `git status` shows 242 renames, and no added or deleted files.
- [x] By hand: the exe shows the Holly icon in Explorer.
- [x] By hand: with the version temporarily set below the latest release, the warning icon appears with the update notice.

## User stories covered

8

## Comments

**Implementation (agent):**

- The 20 tech folders, the icon, and the warning image were moved with `git mv`. Every tech file already started with its folder's breed in lowercase, so no folder held a stray name.
- The 241 paths in `Resources.resx` were rewritten by a script, keeping the file's BOM and CRLF line endings. Each new path was checked to point at an existing file.
- **Checks (agent):** a full `dotnet build --no-incremental` passes with 0 warnings, and the embedded resources were freshly regenerated. `Resources.Designer.cs` has no diff. `git status` shows 242 renames, plus the csproj and `Resources.resx` as modified, with nothing added or deleted.
- The two by-hand criteria (the Holly icon in Explorer, and the warning icon with the update notice) are left for checking by hand.

**Checks (user, by hand):** the Debug build shows the Holly icon in the title bar and on the taskbar.

**Checks (agent):**

- The window and taskbar icon come from the form's own copy in `MonsterDataDisplay.resx`, not from `ApplicationIcon`. So the exe's own icon, which Explorer shows, was checked on its own: the icon pulled from the Debug exe is pixel-identical to `art/icon/HollyIcon.ico` at 32×32.
- With `ViewerVersionID` temporarily set to `0.0.1`, the viewer showed the warning icon, blinking, beside the `?` button. The version was then set back to `1.3.0` and not committed.
