# 04: Rewrite the README for players, and write down the release steps

Status: resolved

Blocked by: 01, 02, 03

Parent: [spec](../spec.md)

## What to build

### `README.md`

Titled "MR1 Advanced Viewer", written for players, with these parts in order:

1. **Intro:** what the viewer is, in a few lines. Say "Monster Rancher 1 DX" in full.
2. **Download:** `MR1AdvancedViewer.exe` from the latest release (`https://github.com/EntityMike/mr1av/releases/latest`). It's the whole viewer, with nothing to install. Link to `CHANGELOG.md` for what changed.
3. **Requirements:**
   - 64-bit Windows 10 or 11. .NET doesn't need to be installed.
   - Monster Rancher 1 DX on Steam, game version 1.0.0.2. That's the version the viewer was tested on, and other versions may work.
   - The viewer is for Monster Rancher 1 DX only. For Monster Rancher 2, link to MR2AV (`https://github.com/Lexichu/mr2av_repo`), described as in the About box. Don't say "DX" for that one, since MR2AV also works with emulators.
4. **What it shows:**
   - **The monster:** breed and breed name, age, remaining lifespan, the six stats and their total, potential, seriousness, guts rate, spoil, fear, loyalty, stress, fatigue, and life index.
   - **The game:** the player's money and the game date.
   - **Training:** the chance of learning a tech at each training location, in the embedded training panel and the Training Calculator. The Training Calculator also shows each tech's name, its type, whether it uses POW or INT, and the stat each location is based on.
   - Check the list against the two windows before finishing, and leave out the always-blank fields.
5. **How to use it:** start the game and the viewer, in either order. Then a **Good to know** part:
   - What Game State's "Not Detected" and "Detected; Running" mean.
   - `---` means the game isn't detected, or that value couldn't be read.
   - Monster name, player name, fame, and stat gains always show `---` for now.
   - The checkbox beside the Training button shows or hides the embedded training panel, and the button opens the Training Calculator. Both can be used at once.
6. **Gotchas:**
   - "Windows protected your PC": it shows because the exe isn't signed, not because anything's wrong with it. Click **More info**, then **Run anyway**.
   - Antivirus: some software may flag the viewer, since it reads another program's memory. The viewer never changes the game's memory. Adding an exception for `MR1AdvancedViewer.exe` fixes it.
7. **The update notice:** what it looks like, where it is, and that it opens the download page. The one request at startup is the only time the viewer uses the network, and if GitHub can't be reached, the viewer works as normal.
8. **Questions and support:** the Monster Rancher Discord, `https://discord.gg/8bgNyFBvHp`.
9. **Thanks:**
   - Koei Tecmo, for releasing Monster Rancher 1 & 2 DX.
   - Fenrick (`https://legendcup.com`), for help with alpha testing.
   - Lexichu, whose MR2AV inspired this viewer. No link here, since Requirements has it.
   - The Monster Rancher community.
10. **Not affiliated with Koei Tecmo:** the viewer is fan-made, and Monster Rancher is theirs. The viewer's code is under the GPL-3.0 license, with a link to `LICENSE`.
11. **Building from source:** one line, with the .NET 10 SDK or later and `dotnet build MonsterRancher1-AdvancedViewer.slnx`.

The Author, Game Version, Usage, Version History, Bugs, and Development Information sections go away. No screenshot.

### `docs/releasing.md`

The steps for every release, done by the repo owner:

1. Set `Version` in `AdvancedViewer/AdvancedViewer.csproj`, and add the version's entry at the top of `CHANGELOG.md`, with any known issues that still apply. Every other change in the release is already on `main`.
2. Commit those two files alone, straight on `main`, as `Release 1.4.0`, with no body.
3. From that commit, with nothing uncommitted, run `dotnet test -c Release`, then `dotnet publish -c Release`. Give the published exe's path, and say to check that its title bar shows the new version.
4. Push `main`, so GitHub has the commit to tag.
5. Create the GitHub release with a new tag that is the plain version, such as `1.4.0`, with no `v`, and `main` as its target. Don't mark it as a pre-release.
6. Attach `MR1AdvancedViewer.exe` only, not the `.pdb` beside it.

Then a short part on why the tag must match the version, covering what players see when it has a `v`, is ahead of the version, or is behind it. Link to ADR 0002 for the rest.

### `CLAUDE.md`

Add one line pointing to `docs/releasing.md` for making a release, and saying the tag is the plain version, with no `v`.

## Acceptance criteria

- [x] The README has the eleven parts in order, and none of the removed sections.
- [x] Everything on the "What it shows" list is in the viewer, and everything the viewer shows is on the list, except the four blank fields.
- [x] The old invite, `dfdvXxFHBz`, appears nowhere outside `.scratch/`.
- [x] `docs/releasing.md` has the six steps and links to ADR 0002, and its commands in step 3 run as written.
- [x] `CLAUDE.md` points to `docs/releasing.md`.
- [x] By hand: each link in the README opens the right page.

## User stories covered

5, 6, 7, 8, 10

## Comments

### Decisions (2026-12-15)

- **"What it shows" lists each field plainly,** grouped as in the window, with no examples or explanations, by the repo owner's choice. The Training Calculator's extra columns are marked "Training Calculator only".
- **Requirements links the game's Steam page,** the same one as the About box, as the old README did.
- **The Thanks are in the repo owner's words,** with Fenrick's link on their name.
- **`CLAUDE.md` gets a short "Releasing" section** with the one line. The line keeps the no-`v` rule beside the pointer, as the ticket asks.
- **`releasing.md` spells out what a tag behind the version does:** it names the wrong version in the notice, and only players already on the tag's version or later never hear of the release.

### Checks (2026-12-15)

- The README's headings are the eleven parts in order, and Author, Game Version, Usage, Version History, Bugs, and Development Information are gone.
- The "What it shows" list was checked against what `MonsterDataDisplay` and `TrainingCalculator` fill in. Every field is on it except monster name, player name, fame, and stat gains, and every item on it is filled in.
- `dfdvXxFHBz` appears nowhere outside `.scratch/`, `.git/`, and the build output.
- Step 3's commands, run as written from the repo root: `dotnet test -c Release` ran 153 tests, all passing, and `dotnet publish -c Release` left `MR1AdvancedViewer.exe` (52.7 MB) in the publish folder, with `MR1AdvancedViewer.pdb` beside it. This was from the working tree, not a release commit.
- **Each link in the README:** the latest release opens the repo's 1.3.0 release, marked Latest. Steam opens the Monster Rancher 1 & 2 DX store page, MR2AV opens Lexichu's `mr2av_repo`, and the Discord invite opens "Monster Rancher Chat". `CHANGELOG.md` and `LICENSE` are in the repo. legendcup.com was checked by the repo owner, since its bot check blocked the browser.
