# 01: One source for the version and file details, and a changelog tied to it

Status: resolved

Parent: [spec](../spec.md)

## What to build

Put the version and the exe's file details in the csproj, have the viewer read them from there, and add a changelog that a test holds to the version.

- **The csproj:**
  - `Version`: `1.3.0`. It isn't bumped here.
  - `Product` and `AssemblyTitle`: "MR1 Advanced Viewer".
  - `Description`: "Shows your monster's hidden stats while you play Monster Rancher 1 DX", with no period.
  - `Copyright`: "© 2022 EntityMike".
  - `IncludeSourceRevisionInInformationalVersion`: `false`, with a comment saying it keeps the commit hash out of the product version.
- **`ToolDetails`,** a static class, reads these from its own assembly, not the entry assembly, which is the test project when the tests run:
  - The name, the version, the name and three-part version together ("MR1 Advanced Viewer 1.3.0"), the description, and the copyright.
  - It also holds the repo as `EntityMike/mr1av` and its page's address, each written once.
  - The attributes are nullable. Handle that without `!` or a warning suppression.
- **The title bar** shows the name and version from `ToolDetails`, replacing the text set in the Designer file plus `ViewerVersionID`.
- **`ViewerVersionID` goes away.** Today's update check compares against `ToolDetails`' version until ticket 02 replaces it.
- **`CHANGELOG.md`** at the repo root:
  - `## x.y.z` headings, newest first, from 1.3.0 down to 1.0.0, with no `v` and no dates.
  - Reworded from the README's Version History. Keep every change a player would notice, use the glossary's terms ("Training Calculator", "embedded training panel"), and drop "Various code cleanup".
  - 1.0.0's entry is a summary of what the viewer showed, not the full list, which goes in the README in ticket 04.
  - 1.3.0's entry ends with a `### Known issues` subsection: monster name, player name, fame, and stat gains aren't shown yet.
  - Nothing about changes made since 1.3.0. Those go in the next release's entry.
- **The README stays as it is.** Ticket 04 rewrites it and removes the history.
- **Tests:**
  - `ToolDetails`' name, version, description, and copyright match the built file's details, read with `FileVersionInfo`. Windows calls the description "Comments" there.
  - The first `## ` heading in `CHANGELOG.md` is the viewer's three-part version. The test project copies the file beside the tests.

## Acceptance criteria

- [x] `dotnet build` shows no warnings, and `dotnet test` passes with the new tests.
- [x] `1.3.0` is written in the csproj and the changelog, and nowhere in the viewer's code.
- [x] Changing only the csproj's `Version`, or only the changelog's newest heading, fails a test. Don't commit that change.
- [x] The changelog has entries for 1.3.0, 1.2.0, 1.1.0, and 1.0.0, and 1.3.0's known issues name all four blank fields.
- [x] By hand: the title bar reads "MR1 Advanced Viewer 1.3.0".
- [x] By hand, on the published exe: Properties → Details shows the name, copyright, and version 1.3.0 with no commit hash, and Task Manager shows "MR1 Advanced Viewer".

## User stories covered

3, 8, 9

## Comments

### Decisions (2026-12-15)

- **A missing attribute throws.** `ToolDetails` handles the nullable attributes with `?? throw`, naming the csproj property. The csproj always sets them, so a missing one is a build mistake, and the tests would hit it at once. Falling back to a blank was the other way, and it would hide the mistake.
- **The title is set in the main window's constructor,** and the Designer file no longer sets `Text`. The Load handler used to add the version to it.
- **Today's update check now compares a four-part version.** `ToolDetails.Version` is 1.3.0.0, so against a `1.3.0` tag it counts as newer, not equal. That branch does nothing, and the icon starts hidden, so players see no change. Ticket 02's `NewerRelease` cuts both to three parts.

### Checks (2026-12-15)

- `dotnet build` shows 0 warnings, and `dotnet test` runs 145 tests, all passing.
- `1.3.0` is in the csproj and `CHANGELOG.md`, and in no `.cs` file of the viewer.
- Setting only the csproj's `Version` to 1.4.0 failed `The_newest_entry_is_the_viewers_version`. So did setting only the changelog's newest heading to `## 1.4.0`. Both were put back and not committed.
- **The published exe's file details,** read with `FileVersionInfo`: ProductName "MR1 Advanced Viewer", ProductVersion `1.3.0` with no commit hash, FileVersion `1.3.0.0`, FileDescription "MR1 Advanced Viewer", which is what Task Manager shows, and LegalCopyright "© 2022 EntityMike".
- **The title bar:** the published exe's running window was titled "MR1 Advanced Viewer 1.3.0".

### Hand checks (2026-12-15)

On the published exe (50.6 MB):

- **Properties → Details** shows File description and Product name "MR1 Advanced Viewer", File version 1.3.0.0, Product version 1.3.0 with no commit hash, and Copyright "© 2022 EntityMike". Original filename reads `MR1AdvancedViewer.dll`, as for any .NET app, since the exe takes its details from the app's dll.
- **Task Manager** lists the process as "MR1 Advanced Viewer", with its window "MR1 Advanced Viewer 1.3.0" under it.
