# 01: Audit the code before 2.0.0

Status: ready-for-agent

Parent: [spec](../spec.md)

## What to build

Review the code that will ship as 2.0.0 for what could go wrong for a player, so it's fixed before the release. Read the whole codebase, not a recent diff: four specs have changed the viewer since 1.3.0, and no one has read all of it at once.

**What to read, in order:**

1. **The main project:** every hand-written file, then the `*.Designer.cs` files, for anchors, docking, fonts, and anything else that changes what a player sees. Skip the generated `Properties/Resources.Designer.cs` and the `.resx` files.
2. **The tests:** whether each one tests what its name says.
3. **The docs:** `README.md`, `CHANGELOG.md`, `CLAUDE.md`, `docs/releasing.md`, the ADRs, `GLOSSARY.md`, `art/README.md`, and `LICENSE`.

Don't review the closed tickets in `.scratch/`: they record what was decided at the time.

**What to look for:**

1. **Crashes,** including exceptions in timer ticks and async handlers, whatever screen the game is on.
2. **Wrong data shown.**
   - In the code: read sizes, signed and unsigned reads, a failed read showing `---`, and the formulas.
   - Against the repo owner's notes on the game's memory: each address and size the viewer reads. The notes say each field's address, its size, and how it was confirmed, and they're kept outside the repo, so ask the repo owner for them when you reach this step. In findings and comments, cite them as the repo owner's notes, never by name or path.
   - No new memory analysis.
3. **Other people's PCs:**
   - display scaling, and several monitors, including where the Training Calculator opens
   - no network
   - no default browser
   - the game run as administrator
   - antivirus blocking the viewer's reads
   - Windows in another language or number format
   - a game version other than the one the README names, since the viewer doesn't check the version
4. **Long sessions:** handles, timers, and memory.
5. **Win32 signatures** and the handling of their errors.
6. **Stale docs and comments, dead code, and tests that don't test what their names say.**

**Standards.** Breaking one of the project's rules is a finding:

- One self-contained `.exe`, with nothing beside it.
- .NET 10 (ADR 0001).
- No new dependency.
- A header on every hand-written file, saying what it's for.
- Release tags that are the plain version, with no `v` (ADR 0002).
- Comments that say why, and stay true as the code around them changes.

**What's left to the repo owner:**

- **Where an address disagrees with the repo owner's notes, or isn't in them,** reading code can't say which is right. List every such field in one batched round, so the repo owner opens the game once and compares each one's number on the game's screen with the viewer's.
- **The game run as administrator, and antivirus,** can't be tried by an agent. Judge both from what the code does when opening or reading the game fails. Ask the repo owner to try one only if its finding is ranked must fix.
- Don't run the viewer against the game.

**Not in scope:** new features, refactors for taste, and style changes that make no difference. Every finding has to name a way something goes wrong.

**Decided already, so made without a finding,** as one commit:

- In `docs/releasing.md` step 3, after `dotnet test -c Release`, add a step: look at the 150% pictures in the test output's `WindowLayouts/` folder for anything the layout checks pass but a player would notice, such as text jammed against an edge or rows out of line. Say that an agent can do the looking.
- In the header of `AdvancedViewer.Tests/WindowLayoutTests.cs`, remove the promise that the by-hand check before a release stays. Keep the note that font scaling only approximates display scaling.

**How it ends:**

- **Findings are recorded** in this ticket's Comments, numbered once and ranked in three groups: must fix before 2.0.0, worth fixing, and fine to leave, most important first within each. Each finding says:
  - where it is
  - what goes wrong, and for whom
  - how likely that is
  - a suggested fix

  End with a line listing what was checked and found fine.
- **The repo owner decides on each one:** fix it now, give it its own ticket, or leave it. Wait for those decisions before fixing anything.
- **Each fix now is its own commit,** with a test wherever the code has a seam for one: the fake game memory, the update check, the pure functions, or the layout tests. Where there's no seam, the Comments say how the fix was checked. A fix that changes a window also gets a look at its 150% pictures.
- **A finding given its own ticket** gets a ticket numbered after this one, written with the repo owner.
- **The final commit** ticks the acceptance criteria and closes this ticket and the spec. The branch merges as it is, with no squash.

## Acceptance criteria

- [ ] Every hand-written file in the main project and every `*.Designer.cs` file has been read. The tests and the docs have been checked against the list above.
- [ ] Every address and size the viewer reads has been checked against the repo owner's notes, and every disagreement has been settled in the game by the repo owner.
- [ ] The findings are in this ticket's Comments, ranked, and each one names what goes wrong.
- [ ] The repo owner has decided on each finding.
- [ ] Every "fix now" finding is fixed in a commit of its own, with a test or a recorded check.
- [ ] `docs/releasing.md` has the step for the layout pictures, and the layout tests' header no longer promises a by-hand check.
- [ ] `dotnet build` shows no warnings, and `dotnet test` passes.

## User stories covered

1–9
