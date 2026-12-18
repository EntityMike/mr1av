# Releasing

The steps every release repeats, done by the repo owner. A release's one-time steps, if it has any, live in its own ticket.

1. **Bump the version.** With every other change going into the release already on `main`, set `Version` in `AdvancedViewer/AdvancedViewer.csproj` to the new version, such as `1.4.0`.
   In `CHANGELOG.md`, add an entry for the new version at the top, such as `## 1.4.0`, listing what changed. Carry over any known issues that still apply, in its own "Known issues" subsection. The changes live there, not in the GitHub release's description.
2. **Commit the bump on its own,** straight on `main`, with only those two files: `Release 1.4.0`, with no body, since the changelog entry is the list of changes. It's the release's last commit and the one the tag points at, so the tagged code says the version it's released as, and the release's changes are all in the commits before it.
3. **Run the tests and publish** from that commit, with nothing uncommitted, so the .exe is exactly the tagged code. From the repo root in Git Bash:

   ```bash
   dotnet test -c Release
   dotnet publish -c Release
   ```

   The .exe is `AdvancedViewer/bin/Release/net10.0-windows/win-x64/publish/MR1AdvancedViewer.exe`. Run it and check that its title bar reads "MR1 Advanced Viewer" and the new version.

   A test fails if the changelog's newest entry isn't the version from step 1, so a bump without its entry, or an entry without its bump, is caught here.

   Look at the 150% pictures that `dotnet test` saved to `AdvancedViewer.Tests/bin/Release/net10.0-windows/WindowLayouts/`. The layout tests already fail on text cut off, controls overlapping, or a control outside its window. Look for what passes those checks but a player would still notice, such as text jammed against an edge or rows out of line. An agent can do the looking.
4. **Push `main`,** so GitHub has the bump commit to tag.
5. **Create the release on GitHub** (the repo's Releases page → Draft a new release), with a new tag that matches the version as a plain number, such as `1.4.0`, with no `v`, and `main` as its target. Leave it unmarked as a pre-release.
6. **Attach `MR1AdvancedViewer.exe` only.** No zip and no `.pdb`, though one sits beside the .exe: the viewer is the one file.

## Why the tag must match the version

The update notice compares the latest release's tag with the running viewer's version, both cut to three parts. The tag is read as a version exactly as written, so:

- A tag such as `v1.4.0` isn't a version, and players on older versions never see the notice.
- A tag ahead of the version bumped in step 1 makes the new release itself show a notice for a version that doesn't exist.
- A tag behind it names the wrong version in the notice, and players already on the tag's version or later never hear of the new release.

[ADR 0002](adr/0002-update-notice-from-github-releases.md) has the rest, including why there are no pre-releases.
