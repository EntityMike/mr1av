# Versioning and docs: one source for the version, the update notice, the About box, and the player docs

Status: ready-for-agent

## Problem Statement

The viewer's version is written by hand in the main window's code, and the csproj sets none, so the exe's file details say 1.0.0.0 whatever the release.

Finding out about a newer release works poorly:

- **The update check can be wrong.** It takes the newest release of any kind, which can be a pre-release, and its catch-all hides every error, including a tag it can't read.
- **The notice is a blinking icon** that opens a message box, and the link in it can't be clicked.
- **It brings in Octokit,** a whole GitHub library several major versions behind, for one request.

Getting help works no better. The About box is a message box whose links can't be clicked, and its Discord invite, also in the README, has expired.

The README mixes instructions for players with the version history and development details that go stale. What the viewer shows is listed only under version 1.0.0's history. There's no changelog, and the steps for making a release aren't written down.

## Solution

Put the version, name, description, and copyright in the csproj, and have the title bar, the About box, and the update check read them from there. Replace Octokit with one request to GitHub's latest release, and the blinking icon with a link in the main window. Make the About box a real window with working links.

Rewrite the README for players, move the version history to a changelog, and write down the release steps. A test ties the changelog's newest entry to the version.

## User Stories

1. As a player, I want a link in the viewer when a newer release is out, so that I can get it in one click.
2. As a player who is offline or behind a firewall, I want the viewer to start and work as normal, so that the update check never gets in my way.
3. As a player asking for help, I want to see my version in the title bar and the About box, so that I can say which one I'm on.
4. As a player, I want links in the About box that open the help page, the Discord, and the game's Steam page, so that I don't have to copy them by hand.
5. As a Monster Rancher 2 player, I want to be pointed to the viewer for that game, so that I don't try to use this one.
6. As a new player, I want the README to say what the viewer shows, what it needs, and how to use it, so that I can start without asking.
7. As a player whose PC warns about the exe, I want the README to explain why, so that I can decide whether to run it.
8. As a player, I want to see what changed in each release, so that I know whether to update.
9. As the repo owner, I want to write the version in one place, so that a release can't show two different versions.
10. As the repo owner, I want the release steps written down, so that each release is made the same way and older copies hear about it.

## Implementation Decisions

### Version and file details

- **The csproj holds them all:**
  - `Version`: `1.3.0`.
  - `Product` and `AssemblyTitle`: "MR1 Advanced Viewer". Task Manager shows the title, which defaults to "MR1AdvancedViewer".
  - `Description`: "Shows your monster's hidden stats while you play Monster Rancher 1 DX".
  - `Copyright`: "© 2022 EntityMike", with the same year as `LICENSE`. No range, so there's no year to update at each release.
  - `IncludeSourceRevisionInInformationalVersion`: `false`. Otherwise .NET adds the commit hash to the product version in the file details.
- **`ToolDetails`,** a static class, reads the name, version, description, and copyright from the assembly, and holds the repo's address. The title bar, the About box, and the update check read them there. `ViewerVersionID` goes away.
- **Versions show as three parts,** such as "MR1 Advanced Viewer 1.3.0".
- **The version stays 1.3.0** until the release commit, with no "Unreleased" section in the changelog. Git history holds the changes until then.
- **No `!` or warning suppressions** to get past the attributes being nullable. The build stays free of warnings.

### The update check

ADR 0002 records why it reads GitHub's latest release, and why tags are plain versions.

- **`UpdateCheck`,** a static class, sends one `HttpClient` GET to `/releases/latest` at startup, with a `User-Agent` header, which GitHub requires, and a 10-second timeout. It runs off the UI thread, so a slow network can't hold up the window.
- **A regex reads the tag.** The Octokit package is removed.
  - Rejected: **`System.Text.Json`.** It's part of .NET, so it would be no new dependency, but one field doesn't need a JSON reader. It would also need a data class, and a catch for an answer it can't read.
- **`NewerRelease(tag, running)` decides,** as a pure function: it returns the tag as a three-part version if it's newer than the running one, and null if it isn't, or isn't a version. Both are cut to three parts first, since `Version` counts 1.4.0 as older than 1.4.0.0.
- **Only the expected failures count as "no newer release":** GitHub can't be reached or answers with an error, or the request times out. An answer with no tag in it reads as no tag. Anything else surfaces in WinForms' error dialog.
  - Rejected: **catching everything.** A bug in the check would look the same as being up to date, so nobody would find it.

### The update notice

- **A link in the main window** reading "Version 1.4.0 is out: download", with the release's own version. The whole text is the link. It opens the latest release's page in the default browser and stays after a click.
- **It sits above Game State,** in space that's empty whether the embedded training panel is shown or hidden, so it never moves and the window keeps its size.
- **Removed:** the warning icon's picture box, its blink timer, tooltip, and message box, the `WarningIcon` resource, and `art/WarningIcon.png`.

### The About box

- **`AboutBox`,** a small fixed-size window titled "About MR1 Advanced Viewer", opened by the "?" button and centered on the main window. The main window keeps updating behind it.
- **In this order:**
  1. The name and version, in bold.
  2. The description.
  3. "© 2022 EntityMike · Code: GPL-3.0 license"
  4. Four links:
     - "Help and changelog": the repo's page.
     - "Support": `https://discord.gg/8bgNyFBvHp`, which doesn't expire.
     - "Get Monster Rancher 1 & 2 DX on Steam": the game's Steam page, as today.
     - "MR2AV, the Advanced Viewer for Monster Rancher 2": `https://github.com/Lexichu/mr2av_repo`. It doesn't say "DX", since MR2AV also works with emulators.
  5. "Not affiliated with or endorsed by Koei Tecmo. Monster Rancher is theirs."
  6. "Enjoy!"
  7. An **OK** button. Enter and Esc close the window too, and focus starts on OK so that Enter doesn't open a link.
- **No picture and no thanks.** The thanks move to the README.
- **The name, version, description, and copyright come from `ToolDetails`,** never written out a second time.

### Opening links

- **`Process.Start` needs `UseShellExecute = true`** to open a web address on .NET 10.
- **If Windows can't open the link,** such as with no default browser, nothing happens. Only that error (`Win32Exception`) is caught.

### README

In this order:

1. **Intro:** what the viewer is, in a few lines.
2. **Download:** a link to the latest release, and a link to the changelog. It's one exe with nothing to install.
3. **Requirements:**
   - 64-bit Windows 10 or 11. .NET doesn't need to be installed.
   - Monster Rancher 1 DX on Steam, game version 1.0.0.2, the version the viewer was tested on. Other versions may work.
   - Monster Rancher 1 DX only, with a link to MR2AV for Monster Rancher 2, described as in the About box.
4. **What it shows:** everything the viewer shows today, including the training odds and tech names. The always-blank fields aren't on this list.
5. **How to use it,** with a **Good to know** part that covers:
   - What Game State's two messages mean.
   - `---` means the game isn't detected or that value couldn't be read.
   - Monster name, player name, fame, and stat gains always show `---` for now.
   - The embedded training panel's checkbox, and the Training Calculator.
6. **Gotchas:**
   - SmartScreen's "Windows protected your PC", which shows because the exe isn't signed, and how to run it anyway.
   - Antivirus software may flag the viewer, since it reads another program's memory. The viewer never changes the game's memory.
7. **The update notice:** what it looks like, and that the one request at startup is the only time the viewer uses the network.
8. **Questions and support:** the Discord invite above.
9. **Thanks:**
   - Koei Tecmo, for releasing Monster Rancher 1 & 2 DX.
   - Fenrick, for help with alpha testing, with a link to `https://legendcup.com`.
   - Lexichu, whose MR2AV inspired this viewer. The link to MR2AV is in Requirements, not here.
   - The Monster Rancher community.
10. **Not affiliated with Koei Tecmo,** and the code's GPL-3.0 license.
11. **Building from source:** one line.

The Author, Version History, Bugs, and Development Information sections go away. No screenshot for now.

### Changelog

- **`CHANGELOG.md` at the repo root:** `## x.y.z` headings, newest first, with no `v` and no dates.
- **The README's history is reworded, not copied.** Every change a player would notice is kept, in the glossary's terms, such as "Training Calculator" rather than "popout". "Various code cleanup" is dropped.
- **1.0.0's entry summarizes what it showed,** since the README now has the full list.
- **1.3.0's entry gets a "Known issues" subsection:** monster name, player name, fame, and stat gains aren't shown yet.

### Release steps

- **`docs/releasing.md`,** done by the repo owner for every release:
  1. Set `Version` in the csproj and add the changelog entry.
  2. Commit those two files alone, straight on `main`, as `Release x.y.z` with no body.
  3. From that commit, with nothing uncommitted, run the tests in Release and then `dotnet publish -c Release`. Check that the published exe's title bar shows the new version.
  4. Push `main`.
  5. Create the GitHub release from `main`, with a plain-version tag and not marked as a pre-release.
  6. Attach `MR1AdvancedViewer.exe` only.
- **It says why the tag must match the version,** and links to ADR 0002 for the rest.
- **`CLAUDE.md` gets one line** pointing to it.

## Testing Decisions

- **`NewerRelease` is tested directly, with no network:** a newer, equal, older, unreadable, empty, and missing tag, a `v` tag, and a three-part tag against the same four-part version.
- **`ToolDetails` is tested against the built file's details,** read the way Windows reads them, so what the viewer shows can't drift from what the file says.
- **The changelog's newest entry has to match the version,** so a bump without its entry, or an entry without its bump, fails. The test project copies `CHANGELOG.md` beside the tests.
- **Checked by hand,** with the results in each ticket's Comments:
  - The update notice, with the version temporarily set below 1.3.0 and not committed. Then offline, where there's no notice and no error.
  - The update notice and the About box at 100%, 125%, and 150% display scaling, with nothing cut off or overlapping. Check the notice with the embedded training panel shown and hidden.
  - Each link in the update notice, the About box, and the README.
  - The published exe's Properties → Details, and its name in Task Manager.

## Out of Scope

- The 1.4.0 release: its version bump, its changelog entry, and publishing it.
- Filling in monster name, player name, fame, and stat gains, and the "TODO" tooltips on those fields.
- Recording where the art came from, and its terms.
- A screenshot in the README.
- GitHub Actions.

## Further Notes

- The new README describes the next release, not the 1.3.0 that players can download today. Don't push `main` until 1.4.0 is released.
