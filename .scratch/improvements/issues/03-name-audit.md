# 03: Audit the tech and breed names against the game

Status: ready-for-agent

Blocked by: 02

Parent: [spec](../spec.md)

## What to build

Check every tech and breed name the viewer shows against Monster Rancher 1 DX, and fix what's wrong as edits to the tables from ticket 02.

- **Source, step 1: the game's own text.** The game's English text is in `MF/BIN/*_MSG_EN.BIN` and `PRG_DAT_EN.BIN`, inside its encrypted `data.bin`, in the game's own text encoding (a search for plain-text "claw" finds nothing).
  - Ask the repo owner where their extracted copy of those files is.
  - Write a throwaway script that decodes them with the character table from `FormatGameText` on the `name-fields` branch, and look for the tech and breed names.
  - Commit none of it: not the script, not the extracted files, and not `data.bin`'s password.
- **Source, step 2, only if step 1 doesn't readily give the names:** rounds with the repo owner. List what needs confirming in batches, such as one main breed's ten techs, and the repo owner looks each one up on LegendCup and answers.
- **No memory analysis** for this ticket.
- **What to check:**
  - Every tech name for every main breed: its spelling, and its (P) or (I) mark for a POW or INT tech.
  - Which training location and level teaches each tech slot, such as Alta Vista level 1 teaching Heavy1.
  - Every breed name's spelling, for every main and sub breed pair the game has. Which pairs it has is already settled: the game's own monster table has 231, and only the others give `??` or `???`.
  - What sub breeds 20–22 are, and what the Breed field should show for them in place of `???`. Their `Breed` values are `Unk1`–`Unk3` in the code. Put what the Breed field should show to the repo owner before changing it.
- **Record the basic techs, but don't add them.** Besides its ten learnable techs, every monster starts with two basic techs, each with a name and a (P) or (I) mark. The viewer shows no basics yet, so they stay out of the tables. If step 1 gives them, list each main breed's two basics in the Comments, ready for a future feature that shows a monster's techs. Don't start a round with the repo owner just for these.
- **Confirm whether Worm has two techs named Pierce.** LegendCup lists two: a basic at range 2 and a learnable one at range 3. If the game gives either one another name, note it in the Comments. Their tech images carry the range for now, as `worm-pierce2-p.png` and `worm-pierce3-p.png` in `art/techs/worm/`, and `art/techs/techs.csv` lists both as Pierce: rename the images and fix the CSV to match what the game says.
- **The viewer matches the game,** even where the game's text is a mistranslation, as with "Gia". A comment in the table says so wherever that applies.
- **Each fix is an edit to the table data,** with the golden file updated in the same commit. Fixes to `FormatBreed` for sub breeds 20–22 update the `MRUtilitiesTests` rows that pin "???" in the same commit.

## Acceptance criteria

- [ ] Every tech name, every slot's location and level, and every breed name of the game's 231 pairs has been checked. The Comments record the source used and list every name that changed.
- [ ] Each fix changes table data only, with the golden file updated in the same commit.
- [ ] The Breed field for sub breeds 20–22 shows what the repo owner agreed to.
- [ ] If the game's text gives them, the Comments list each main breed's two basic techs with their marks, and the tables don't include them.
- [ ] Nothing extracted or decoded from the game, and no script or password, is committed.
- [ ] `dotnet build` shows no warnings, and `dotnet test` passes.
- [ ] By hand, if any name changed: a monster with that tech or breed shows the new name in the viewer.

## User stories covered

11, 12

## Comments
