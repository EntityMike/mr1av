# 01: Audit the code before 2.0.0

Status: resolved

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

- [x] Every hand-written file in the main project and every `*.Designer.cs` file has been read. The tests and the docs have been checked against the list above.
- [x] Every address and size the viewer reads has been checked against the repo owner's notes, and every disagreement has been settled in the game by the repo owner.
- [x] The findings are in this ticket's Comments, ranked, and each one names what goes wrong.
- [x] The repo owner has decided on each finding.
- [x] Every "fix now" finding is fixed in a commit of its own, with a test or a recorded check.
- [x] `docs/releasing.md` has the step for the layout pictures, and the layout tests' header no longer promises a by-hand check.
- [x] `dotnet build` shows no warnings, and `dotnet test` passes.

## User stories covered

1–9

## Comments

### The audit (2026-12-17)

Every hand-written file in the main project was read, then every `*.Designer.cs` file, the tests, and the docs, against the ticket's list. Before any fix, `dotnet build` showed no warnings and all 200 tests passed.

Besides reading, a throwaway test (not committed) built the windows the way the layout tests do, at 100%, 125%, and 150%, and ran the layout tests' checks on:

- the main window for every main and sub breed pair, 0–19 by 0–22
- the Training Calculator for every main breed
- extreme values: every stat at 999, money at 99,999,999, stress and fatigue at 255, and every field at its most negative or largest value, as another game version or a screen with no active monster might give
- the update notice with the embedded training panel hidden

**Checked against the repo owner's notes on the game's memory:** every address and size the viewer reads agrees with them, so there's no round of checks in the game. The notes confirm seriousness on four monsters. They list the stats block, age, lifespan, potential, money, and the date as already in the viewer, with no separate confirmation of their own, but each fits the layout the notes describe. Guts rate and both breeds are read as one byte from a two-byte slot, which gives the same value for anything under 256.

Findings are numbered once across the three groups, most important first within each.

#### Must fix before 2.0.0

None. Nothing found crashes, shows a wrong value, or stops the viewer working on a PC unlike the repo owner's in a way a player is likely to meet.

#### Worth fixing

**1. Worm / Special3's breed name is cut off.**
- **Where:** the Breed Name box, `tbBreedName` in `MonsterDataDisplay.Designer.cs` (107 px wide at 100%), showing `BreedNames`' "Express Worm (Red)".
- **What goes wrong:** it shows "Express Worm (Re" at 100%, 125%, and 150%. It's the only one of the 231 pairs that doesn't fit.
- **For whom, how likely:** every player with that monster, every time it's shown. It's the most visible thing the audit found, but only one breed has it. The name was the same before the name audit, so it isn't new in 2.0.0.
- **Suggested fix:** make the box wide enough for the name. Only 8 px separate it from Player Name, so either:
  - narrow Monster Breed (120 px, wider than its longest text needs) and move Breed Name left
  - or move Player Name and Player Money right

  Finding 3's test would then cover it.

**2. One of Hare's tech names runs into its Type at 125%.**
- **Where:** the Training Calculator's Barees row, `labWither1TechName` at x 183 beside `label37` ("Wither1") at x 289, in `TrainingCalculator.Designer.cs`.
- **What goes wrong:** "Tomoe Throw (P)" ends where "Wither1" starts, with no space between them. It stays readable, and it's fine at 100% and 150%.
- **For whom, how likely:** players with a Hare main breed at 125% display scaling.
- **Suggested fix:** move the left Type column (`label32`–`label37`) a few pixels right, if the window has room, or widen the gap between the columns.

**3. The layout tests only ever show one monster.**
- **Where:** `WindowLayoutTests.cs` fills every window from the fixture, Henger / Gali.
- **What goes wrong:** a name from any other breed is never checked. Findings 1 and 2 got through that way, and a later name fix could cut off another.
- **For whom, how likely:** contributors, whenever a name or a box changes. It's likely to come up again with the names spec, whose names are longer.
- **Suggested fix:** a layout test that puts every breed and breed name into the main window, and every main breed's tech names into the Training Calculator, at each scaling, using one window per scaling rather than one per breed. It needs a way to set chosen bytes in `FakeGameMemory`, such as the main and sub breed. A test window for every pair took about 50 s, which is too slow for every `dotnet test`.

**4. A game run as administrator shows "Not Detected" for good, with nothing saying why.**
- **Where:** `Win32GameMemory.FindGame`: `MainModule` throws access denied, and the catch treats that the same as no game.
- **What goes wrong:** the game is plainly running and the viewer never finds it. The player has no way to tell why.
- **For whom, how likely:** low. It needs the player to run Steam or the game as administrator, which nothing asks them to do. When it happens, the viewer can't be used at all.
- **Suggested fix:** a line in the README's Gotchas: if Game State stays Not Detected while the game is running, the game may be running as administrator, so run the viewer as administrator too, or neither. No code change.

**5. Stale docs and comments,** each of which misleads someone reading it cold:
- **ADR 0002** says stripping a `v` "would only help copies from 1.4.0 on". There won't be a 1.4.0: it's copies from 2.0.0 on.
- **The README's update notice example,** "Version 1.4.0 is out: download", would show a version older than 2.0.0 to a player who has 2.0.0. An example such as 2.1.0 reads right.
- **`MRUtilitiesTests.cs`' header** says most tests pin what the functions returned before any change. The breed tests now pin "(Special)", a deliberate change from the name audit.
- **`LookupsGoldenFileTests.cs`' header** says the golden file "was generated once from the code as it was". The name audit's fixes have changed it since.
- **`MRUtilities.FormatGameDate`'s comment** says a year past 9999 "will break". A year byte above 0x99 shows a letter, such as "A0", rather than breaking anything.
- **Suggested fix:** one-line edits.

#### Fine to leave

**6. Antivirus that blocks full access to the game shows "Not Detected".** `OpenProcess(PROCESS_ALL_ACCESS)` failing returns quietly. The full access is kept on purpose for later features (memory-reader spec), and the README's Antivirus section already covers the viewer being blocked.

**7. Values with no active monster, or from another game version, can overflow their boxes.** With every field at its most negative value, such as a stat of -32768, the six stat boxes, Lifespan, Money, Age, and Game Date cut off their text at 125% and up. Nothing crashes: every function gave text for every value tried, and every breed and tech lookup gives "???" outside its table. Real values all fit: stats at 999, money at 99,999,999, and every breed name but finding 1's.

**8. Dead code:** the commented-out `MON_SERIOUSNESS_ADDR_OFFSET = 0x0032C468` in `GameReader.cs`, which the repo owner's notes list as a fame candidate. Nothing goes wrong today. The one risk is someone uncommenting it as seriousness.

**9. The About box makes a bold `Font` each time it opens** and doesn't dispose it. The finalizer frees it, so nothing builds up.

**10. `HasExited` sits outside `FindGame`'s catch.** It could throw only if Windows refused a query handle to a process the viewer already has full access to. It hasn't been seen.

**11. `1.4.0` as an example** in `docs/releasing.md`, `CLAUDE.md`, code comments, and `UpdateCheckTests`. Each is a made-up version that still reads right, unlike finding 5's.

**Checked and found fine:**
- **Win32 signatures:** `OpenProcess`, `CloseHandle`, and `ReadProcessMemory` have the right sizes for a 64-bit exe, `BOOL` marshals correctly, and a partial read gives null.
- **Long sessions:** the handle is closed once on release and on close. `HasExited` and the scan's `Process` objects don't keep handles. There are two timers, a closed Training Calculator is disposed, and there's one `HttpClient` per start.
- **Crashes:** no network, a timeout, or an error status are caught. Anything else in the update check reaches WinForms' dialog, on purpose. No default browser is caught in `WebLink`. The game exiting mid-scan is caught.
- **Several monitors and display scaling:** the Training Calculator opens on the main window's screen within its working area, and the layout tests' named exceptions are still the only problems.
- **Another language or number format:** `InvariantGlobalization` is set and tested, and nothing parses localized text.
- **Standards:** one self-contained exe, .NET 10, no new dependency, a header on every hand-written file, and plain-version tags.
- **Tests:** no test was found that doesn't test what its name says.

### The repo owner's decisions, and the fixes (2026-12-17)

- **1, fixed, though not as first suggested.** Narrowing Monster Breed didn't work. At 125%, Windows Forms grows a box by the font's average character width, from 7 to 8 px (about 1.13×), while the text grows about 1.27×, so Monster Breed needs nearly all its 120 px for "Dragon / (Special)". Instead, Monster Name and Player Name each gave 10 px (100 → 90), Breed Name grew from 107 to 129 px, Monster Breed moved 10 px left, and the captions stayed centered. Nothing else moved, and the window's size is unchanged. The repo owner approved it from before and after pictures at all three scalings.
- **1, a note for the names spec.** The name screen allows 12 characters, and the widest 12 (all Ms or all Ws) need 132, 168, and 204 px of text at 100%, 125%, and 150%. The name boxes have 86, 98, and 123 px now, and had about 96, 109, and 137 before. A box for any 12-character name needs about 150 px at 100%, and the top row has no room for two of them. So the names spec has to rework the top row whatever this fix did.
- **2, fixed.** Moving only the left Type column ran it into the L2 boxes. So everything from that column rightward moved 6 px right, and the Training Calculator got 6 px wider (609 → 615 px).
- **3, fixed.** Two layout tests, at each scaling, fill the main window with the widest breed and breed name, and the Training Calculator with the widest tech name for each slot. Each is the widest as drawn in that box's font, worked out from the lookups. The test was written first and failed on findings 1 and 2, the same problems the throwaway check found, and it went in last, after their fixes.
- **4, fixed in the README only,** under Gotchas, as "Game State stays "Not Detected"", which also points to the Antivirus section.
- **5, fixed.** The ADR says "copies after 1.3.0". The README's update notice paragraph names no example version. The three comments are corrected.
- **6–11, left,** as recommended.

`dotnet build` shows no warnings, and all 206 tests pass.
