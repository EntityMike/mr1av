# 02: Publish one self-contained exe with one command

Status: resolved

Blocked by: 01

Parent: [spec](../spec.md)

## What to build

Put the publish settings in the csproj, so `dotnet publish -c Release` builds the release exe on any copy of the repo.

- In the csproj's main `PropertyGroup`, with no conditions, set `RuntimeIdentifier` to `win-x64`, and turn on `PublishSingleFile`, `PublishSelfContained`, `EnableCompressionInSingleFile`, and `IncludeNativeLibrariesForSelfExtract`.
- Use `PublishSelfContained` rather than `SelfContained`, so Debug builds don't bundle the runtime.
- In CLAUDE.md's Commands:
  - Change the Debug exe path to `bin/Debug/net10.0-windows/win-x64/`.
  - Add the publish command, `dotnet publish -c Release`, and where its exe lands.
- Record the published exe's size in this ticket's Comments, next to 1.3.0's 138 MB. If it's bigger than 138 MB, stop and ask the repo owner before going on.

## Acceptance criteria

- [x] `dotnet publish -c Release` makes a single `MR1AdvancedViewer.exe` that needs no other file beside it.
- [x] A Debug build doesn't copy the .NET runtime into `bin/`.
- [x] The published exe's size is recorded here, and it's under 138 MB.
- [x] By hand, with the game running: the published exe, copied alone into an empty folder, starts and shows the monster's values.

## User stories covered

2, 5

## Comments

2026-12-03, implementation checks:

- `dotnet publish -c Release`, run from the repo root, makes `AdvancedViewer/bin/Release/net10.0-windows/win-x64/publish/MR1AdvancedViewer.exe`. Beside it is only `MR1AdvancedViewer.pdb`, the debug symbols, which the exe doesn't need.
- The published exe is 53,414,936 bytes (about 51 MB), against 1.3.0's 138 MB.
- After deleting `bin/` and `obj/`, a Debug build has 0 warnings and puts its exe in `bin/Debug/net10.0-windows/win-x64/`. That folder is 2.6 MB and holds only the app's own files and `Octokit.dll`, with no .NET runtime.
- The published exe, copied alone into an empty folder, starts and shows the window titled "MR1 Advanced Viewer 1.3.0". The game wasn't running, so the check with the monster's values is still to do.

2026-12-03, by-hand check:

- With the game running, the published exe, run alone from a folder, shows the monster's values (checked by the repo owner).
