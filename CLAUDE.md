# Project instructions

## What this is

A Windows tool that shows a Monster Rancher 1 DX player their monster's hidden stats and other game data while they play, by reading the running game's memory. It's a WinForms app shipped as a single `.exe`.

## Commands

Run from the repo root in Git Bash.

```bash
# Build
dotnet build MonsterRancher1-AdvancedViewer.slnx

# Test: builds and runs AdvancedViewer.Tests (no game needed)
dotnet test

# Run the viewer (start the game first, or it shows "Not Detected")
AdvancedViewer/bin/Debug/net10.0-windows/win-x64/MR1AdvancedViewer.exe

# Publish the release exe: one self-contained file, nothing else needed beside it
dotnet publish -c Release
# It lands at AdvancedViewer/bin/Release/net10.0-windows/win-x64/publish/MR1AdvancedViewer.exe
```

## After a UI change

`dotnet test` saves a picture of every window state at 100%, 125%, and 150% font scaling to `AdvancedViewer.Tests/bin/Debug/net10.0-windows/WindowLayouts/`. Look at the ones the change touches.

## Releasing

`docs/releasing.md` has the steps. The release's tag must be the plain version from the csproj, such as `1.4.0`, with no `v`, or the update notice is wrong.

## Agent skills

### Issue tracker

Tickets are local Markdown files under `.scratch/<feature-slug>/`, where the slug matches the feature branch name. See `docs/agents/issue-tracker.md`.

### Triage labels

The five default roles (`needs-triage`, `needs-info`, `ready-for-agent`, `ready-for-human`, `wontfix`), recorded as a `Status:` line in each ticket. See `docs/agents/triage-labels.md`.

### Domain docs

Single-context: one `GLOSSARY.md` and `docs/adr/` at the repo root. See `docs/agents/domain.md`.
