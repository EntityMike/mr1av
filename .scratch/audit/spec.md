# Audit: a whole-codebase review before 2.0.0

Status: ready-for-agent

## Problem Statement

2.0.0 is the first release since 1.3.0, and four specs have changed the viewer since then: the move to .NET 10, the memory reader, versioning and docs, and the improvements. Each spec was reviewed as it went, but no one has read the whole codebase at once with one question: what could go wrong for a player?

Some ways things go wrong only show across the whole codebase, or only on someone else's PC:

- **A crash** in a timer tick or an async handler, which brings up Windows Forms' crash dialog while the player is in the game.
- **A wrong number shown with confidence,** such as an address or a read size that's slightly off. Most of the viewer's addresses are older than the repo owner's notes on the game's memory, and nothing has compared the two.
- **Something that works on the repo owner's PC but not on a player's:** another display scaling, several monitors, no network, no default browser, the game run as administrator, antivirus, Windows in another language, or another version of the game.
- **A long session** that leaks handles, timers, or memory.
- **A Win32 call** with the wrong signature, or whose failure isn't handled.
- **Docs and comments that no longer match the code,** dead code, and tests that don't test what their names say.

The release steps also promise something they don't do. The window layout tests only approximate Windows' display scaling with font scaling, and their header says that "the by-hand check before a release stays", but `docs/releasing.md` has no such step.

## Solution

One audit ticket reads the whole codebase against a fixed list of things to look for. Each finding names a way something goes wrong and is ranked: must fix before 2.0.0, worth fixing, or fine to leave. The repo owner decides on each one. Small fixes are made under the audit ticket, one commit each, with a test wherever the code allows one. Bigger ones become tickets of their own.

The release steps get a step that has already been decided: after the tests run, look at the 150% layout pictures. That replaces the by-hand display-scaling check.

## User Stories

1. As a player, I want the viewer never to bring up a crash dialog while I play, whatever screen the game is on, so that I can leave it open beside the game.
2. As a player, I want every number the viewer shows to be the game's real value, so that I can trust it.
3. As a player on a PC unlike the repo owner's, I want the viewer to work with my display scaling, my monitors, my language, and my network, so that it isn't only tested on one machine.
4. As a player who keeps the viewer open for hours, I want it to use no more handles, timers, or memory at the end than at the start, so that it never slows the game down.
5. As a contributor, I want the docs, comments, and file headers to match the code, so that I can trust them when I read the code cold.
6. As a contributor, I want each test to test what its name says, so that a passing test means what I think it does.
7. As the repo owner, I want every finding ranked and explained, with what goes wrong and how likely it is, so that I can decide what to fix before 2.0.0.
8. As the repo owner, I want each fix in its own commit, so that I can read or revert any one of them alone.
9. As the repo owner releasing a version, I want the release steps to check the layout pictures, so that no display-scaling check depends on my remembering it.

## Implementation Decisions

### One audit ticket, and no release ticket

- **Ticket 01 is the audit.** A fix too big for it gets a ticket of its own, numbered after it.
- **There's no release ticket.** After the branch merges, 2.0.0 is released by following `docs/releasing.md`. Fixes a player would notice go into 2.0.0's changelog entry then, as its step 1 says.

### What the audit reads, in order

1. **The main project:** every hand-written file, then the `*.Designer.cs` files, for anchors, docking, fonts, and anything else that changes what a player sees. It skips the generated `Properties/Resources.Designer.cs` and the `.resx` files.
2. **The tests:** whether each one tests what its name says.
3. **The docs:** `README.md`, `CHANGELOG.md`, `CLAUDE.md`, `docs/releasing.md`, the ADRs, `GLOSSARY.md`, `art/README.md`, and `LICENSE`.

The closed tickets in `.scratch/` aren't read: they record what was decided at the time and aren't kept up to date.

### What it looks for

- **Crashes,** including exceptions in timer ticks and async handlers, whatever screen the game is on.
- **Wrong data shown.** The code is checked for read sizes, signed and unsigned reads, a failed read showing `---`, and the formulas. Each address and size the viewer reads is also checked against the repo owner's notes on the game's memory, which say each field's address, its size, and how it was confirmed. The notes are kept outside the repo, so the ticket asks the repo owner for them, and findings cite them only as the repo owner's notes. The audit does no new memory analysis.
- **Other people's PCs:**
  - display scaling, and several monitors, including where the Training Calculator opens
  - no network
  - no default browser
  - the game run as administrator
  - antivirus blocking the viewer's reads
  - Windows in another language or number format
  - a game version other than the one the README names, given that the viewer doesn't check the version
- **Long sessions:** handles, timers, and memory.
- **Win32 signatures** and the handling of their errors.
- **Stale docs and comments, dead code, and tests that don't test what their names say.**

### Standards

The project's own rules count as standards, so breaking one is a finding:

- One self-contained `.exe`, with nothing beside it.
- .NET 10 (ADR 0001).
- No new dependency.
- A header on every hand-written file, saying what it's for.
- Release tags that are the plain version, with no `v` (ADR 0002).
- Comments that say why, and stay true as the code around them changes.

### What's left to the repo owner

- **Comparing values in the game, only where an address disagrees with the repo owner's notes** or isn't in them. Reading code can't say which one is right. All of them are asked in one batched round, so the repo owner opens the game once and compares each field's number on the game's screen with the viewer's.
- **Running the game as administrator, and antivirus,** which the agent can't try. Both are judged from what the code does when opening or reading the game fails. The repo owner is asked to try one only if its finding is ranked must fix.

### Findings

- **Each finding says** where it is, what goes wrong and for whom, how likely that is, and a suggested fix.
- **They're ranked in three groups:** must fix before 2.0.0, worth fixing, and fine to leave. They're numbered once across the groups, most important first within each.
- **They're recorded in the audit ticket's Comments,** with a closing line listing what was checked and found fine.
- **The repo owner decides on each one:** fix it now, give it its own ticket, or leave it.
- **Not in scope:** new features, refactors for taste, and style changes that make no difference. Every finding has to name a way something goes wrong.

### Fixes

- **Each fix is its own commit,** one per finding.
- **Each fix gets a test wherever the code allows one,** through the fake game memory, the update check, the pure functions, or the layout tests. Where there's no seam for one, the ticket's Comments say how the fix was checked.
- **Commits that need no decision from the repo owner:** looking at the layout pictures becomes a release step (see below), as one commit.

### The release step for the layout pictures

- **`docs/releasing.md` step 3** gets a step: after `dotnet test -c Release`, look at the 150% pictures in the test output's `WindowLayouts/` folder for anything the layout checks pass but a player would notice, such as text jammed against an edge or rows out of line. It says an agent can do the looking.
- **The header of `WindowLayoutTests.cs`** no longer promises a by-hand check before a release. It still says that font scaling only approximates display scaling.
- **What this gives up:** what real display scaling does that font scaling doesn't copy, such as the title bar, the icons, and a window dragged between monitors with different scaling.

### Branch and commits

- **The branch is `audit`.**
- **One commit per fix,** then a final commit that ticks the acceptance criteria and closes the ticket and the spec.
- **It merges as it is, with no squash,** so each fix stays readable on its own.

## Testing Decisions

- **A fix gets a test wherever the code has a seam for one.** The test fails before the fix and passes after it.
- **The layout tests check every UI fix.** A fix that changes a window also gets a look at its pictures at 150%.
- **`dotnet build` shows no warnings, and `dotnet test` passes,** before the first fix and after the last.

## Out of Scope

- **The 2.0.0 release itself:** its version bump, its changelog entry, and publishing it. It follows `docs/releasing.md` after this branch merges.
- **New features,** such as the monster and player names, fame, stat gains, or the frozen monsters.
- **Moving the repo owner's notes on the game's memory into the repo.** That fits better with the names spec, which adds the first new addresses.
- **A version check for the game.** The decision not to have one stands. The audit only says what the viewer does with another version's memory.
- **Refactors for taste and style changes that make no difference.**
