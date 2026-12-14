# 01: One source for the version and file details, and a changelog tied to it

Status: ready-for-agent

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

- [ ] `dotnet build` shows no warnings, and `dotnet test` passes with the new tests.
- [ ] `1.3.0` is written in the csproj and the changelog, and nowhere in the viewer's code.
- [ ] Changing only the csproj's `Version`, or only the changelog's newest heading, fails a test. Don't commit that change.
- [ ] The changelog has entries for 1.3.0, 1.2.0, 1.1.0, and 1.0.0, and 1.3.0's known issues name all four blank fields.
- [ ] By hand: the title bar reads "MR1 Advanced Viewer 1.3.0".
- [ ] By hand, on the published exe: Properties → Details shows the name, copyright, and version 1.3.0 with no commit hash, and Task Manager shows "MR1 Advanced Viewer".

## User stories covered

3, 8, 9

## Comments
