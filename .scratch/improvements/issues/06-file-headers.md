# 06: Add the missing file headers

Status: ready-for-agent

Blocked by: 01, 02, 04

Parent: [spec](../spec.md)

## What to build

A short header comment at the top of each hand-written source file that has none, saying what the file is for, in the style of the files that already have one. It comes after the tickets that rewrite these files, so each header describes the file as it ends up.

- **Add a header to:** `MRUtilities.cs`, `MonsterDataDisplay.cs`, `TrainingCalculator.cs`, and `Program.cs`.
- **The viewer's csproj** gets a comment at the top saying what it builds, as the test project's has.
- **Rewrite `Win32GameMemory.cs`' header** to say what the class does, not what code it replaced or where its address map went.
- **Leave the `*.Designer.cs` files alone.** The Windows Forms designer rewrites them and would drop a header.
- **Comments only:** no code changes.

## Acceptance criteria

- [ ] Every `.cs` file in `AdvancedViewer/` and `AdvancedViewer.Tests/`, other than the `*.Designer.cs` files, starts with a header comment.
- [ ] No header or comment describes what code a file replaced.
- [ ] The diff changes comments only, and `dotnet build` shows no warnings.

## User stories covered

16

## Comments
