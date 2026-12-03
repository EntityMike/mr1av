# 02: Publish one self-contained exe with one command

Status: ready-for-agent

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

- [ ] `dotnet publish -c Release` makes a single `MR1AdvancedViewer.exe` that needs no other file beside it.
- [ ] A Debug build doesn't copy the .NET runtime into `bin/`.
- [ ] The published exe's size is recorded here, and it's under 138 MB.
- [ ] By hand, with the game running: the published exe, copied alone into an empty folder, starts and shows the monster's values.

## User stories covered

2, 5

## Comments
