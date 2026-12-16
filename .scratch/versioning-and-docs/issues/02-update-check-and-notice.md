# 02: Check GitHub's latest release, and show the update notice as a link

Status: resolved

Blocked by: 01

Parent: [spec](../spec.md)

## What to build

Replace the Octokit update check with one request, and the blinking warning icon with a link. ADR 0002 says why it reads the latest release, and why tags are plain versions.

- **`UpdateCheck`,** a static class:
  - Sends one `HttpClient` GET to `https://api.github.com/repos/EntityMike/mr1av/releases/latest`, built from `ToolDetails`' repo, with a `User-Agent` header and a 10-second timeout.
  - Reads `tag_name` with a regex. An answer with no tag gives no match, which counts as a missing tag.
  - `NewerRelease(tag, running)` is a pure function. It returns the tag as a three-part version if it's newer than the running version, and null if it isn't, or isn't a version. Cut both to three parts before comparing. Strip nothing from the tag, so a `v` tag gives null.
  - Catches only `HttpRequestException` (GitHub can't be reached, or answers with an error), and `TaskCanceledException` (the timeout). Each counts as no newer release. Say in a comment which exception means which.
- **The main window** runs the check once at startup, off the UI thread. The catch-all around today's check goes away, so anything unexpected surfaces in WinForms' error dialog.
- **The update notice:**
  - A link reading "Version 1.4.0 is out: download", with the release's own version. The whole text is the link.
  - It sits above Game State, in the space that's empty whether the embedded training panel is shown or hidden. It isn't one of the controls that move with the panel, and the window keeps its size.
  - It's hidden until the check finds a newer release, and stays after a click.
  - It opens `https://github.com/EntityMike/mr1av/releases/latest` in the default browser.
- **Opening a link** is one small shared method, since the About box in ticket 03 uses it too. It calls `Process.Start` with `UseShellExecute = true`, and catches only `Win32Exception`, for when Windows can't open the link. Nothing happens then.
- **Remove:**
  - The Octokit package and its `using`.
  - `pbWarningIcon`, its tooltip, its click handler, and its message box.
  - `versionWarningBlinkTimer` and its tick handler.
  - The `WarningIcon` resource, from both `Resources.resx` and `Resources.Designer.cs`, and `art/WarningIcon.png`. The tech images stay.
- **Tests for `NewerRelease`,** with no network:
  - A newer, equal, and older tag.
  - An unreadable, empty, and missing (null) tag, and a `v` tag.
  - A three-part tag against the same four-part version.

## Acceptance criteria

- [x] `dotnet build` shows no warnings, and `dotnet test` passes with the new tests.
- [x] Octokit, `pbWarningIcon`, `versionWarningBlinkTimer`, and `WarningIcon` appear nowhere in the code or the project files, and `Octokit.dll` isn't in a clean build's output.
- [x] The update check has no bare `catch` and no `catch (Exception)`.
- [x] By hand, with the csproj's `Version` temporarily set to `1.2.0`: the notice reads "Version 1.3.0 is out: download", clicking it opens the release's page, and it stays. Don't commit that change.
- [ ] By hand, with that same change: nothing is cut off or overlapping at 100%, 125%, and 150% display scaling, with the embedded training panel shown and hidden.
- [x] By hand, at version 1.3.0: no notice shows.
- [ ] By hand, offline: the viewer opens at once, with no notice and no error.

## User stories covered

1, 2

## Comments

### Decisions (2026-12-15)

- **A regex reads the tag,** not `System.Text.Json`, which the ticket first asked for. One field doesn't need a JSON reader, and the regex can't fail: an answer it can't read gives no match, and so no newer release. That drops the data class and the `JsonException` catch the JSON reader needed. The first match is the release's own tag, since a quote inside a string, such as in the release notes, is escaped and doesn't match.
- **A two-part tag such as `1.4` counts as a version,** and reads as 1.4.0. `Version` parses it, and cutting to three parts fills in the 0. Tags are three-part, so it shouldn't come up.
- **The notice is a fixed-size link,** 236 × 23 at 100%, right-aligned to Game State's box, in the empty band between the moving controls and Game State. Its height matches the text boxes', so the underline has room when it scales.
- **The check runs in `Task.Run`,** so the request's setup, such as finding a proxy, stays off the UI thread too.
- **The window checks `IsDisposed`** after the answer comes, in case it was closed first.

### Checks (2026-12-15)

- A clean Debug build shows 0 warnings, and `dotnet test` runs 153 tests, all passing, with 9 new update-check cases.
- Octokit, `pbWarningIcon`, `versionWarningBlinkTimer`, and `WarningIcon` appear in no `.cs`, `.csproj`, `.resx`, or `.slnx` file, and the clean build's output has no `Octokit.dll`. The README still mentions Octokit; ticket 04 rewrites it. ADR 0002 names it as the rejected option.
- `UpdateCheck` catches only `HttpRequestException` and `TaskCanceledException`, and `WebLink` only `Win32Exception`.
- **At 1.2.0,** built with `-p:Version=1.2.0` so the csproj didn't change: the title bar read "MR1 Advanced Viewer 1.2.0", and the notice read "Version 1.3.0 is out: download", right-aligned above Game State, at 100% scaling. It stayed in the same place with the embedded training panel hidden, with nothing cut off or overlapping. The click wasn't checked.
- **At 1.3.0,** the Debug build showed no notice.
- **Clicking the notice,** checked by the repo owner on the 1.2.0 build, opened the latest release's page, and the notice stayed.
- **Not checked, by the repo owner's choice:** 125% and 150% scaling, since the window's scaling was tested before, and offline.
