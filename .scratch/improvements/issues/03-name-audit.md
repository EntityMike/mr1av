# 03: Audit the tech and breed names against the game

Status: resolved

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

- [x] Every tech name, every slot's location and level, and every breed name of the game's 231 pairs has been checked. The Comments record the source used and list every name that changed.
- [x] Each fix changes table data only, with the golden file updated in the same commit.
- [x] The Breed field for sub breeds 20–22 shows what the repo owner agreed to.
- [x] If the game's text gives them, the Comments list each main breed's two basic techs with their marks, and the tables don't include them.
- [x] Nothing extracted or decoded from the game, and no script or password, is committed.
- [x] `dotnet build` shows no warnings, and `dotnet test` passes.
- [x] By hand, if any name changed: a monster with that tech or breed shows the new name in the viewer.

## User stories covered

11, 12

## Comments

### Sources (2026-12-16)

Step 1 gave every name, so no rounds with the repo owner were needed. Nothing extracted or decoded from the game, and no script, was committed.

- **Breed names: the game's encyclopedia text,** `MF/BIN/ZUKANMSG_EN.BIN`, from the repo owner's extracted copy of `data.bin`. It stores each character as two bytes: the character from `FormatGameText`'s table in the low byte, and 0x01 in the high one. It has one entry per monster. In file order, each starter breed's (Dino to Plant) entries come in sub breed order, and from Dragon on the pure breed comes first, then the rest in sub breed order. Its "No." numbers aren't in that order: seventeen special breeds, such as Mt. Tecmo and the second of Golem's two Bikinis, are numbered 216–232. Matching that order against the game's 231 pairs, plus Monol / Special3 (see Decisions), puts every one of its 232 names on its pair, and the 206 names that already matched line up with no gaps.
- **Tech names: the game's executable, `MF.exe`,** in the same two-byte text, holds a table of twelve names for each main breed, each name padded to twelve characters. Each main breed's names are its two basic techs and then its ten learnable ones, in the viewer's slot order, Hit1 to Special2.
- **The slot order is confirmed by the game's range table** in `PRG_DAT_EN.BIN`, which lists each main breed's techs by range, one to four. All 200 learnable techs sit at the range `art/techs/techs.csv` gives for their slot.
- **Locations and levels: the game's training text** in `IKS_MSG_EN.BIN` names the kind of tech each location teaches: Alta Vista "Power Ravage" (LIF), Tonga "Spot Ravage" (SKI), Barees "Intimidation" (INT), Hartville "Far Ravage" (SPD), Salem "Big Ravage A" (POW), and Reno "Big Ravage B" (DEF). That matches the viewer: Heavy, Hit, Wither, and Ranged at Alta Vista, Tonga, Barees, and Hartville, and Special1 and Special2 at Salem and Reno. The game's text doesn't say which tech of a pair is level 1. The viewer takes the first of the two in the game's table, and `art/techs/techs.csv` agrees for all 200, as where a pair shares a name: Scuff is level 1 and Deep Scuff level 2. No location or level changed.
- **(P) and (I) marks: the game's text doesn't give them.** All 200 agree with `art/techs/techs.csv`, so no round was asked for. That CSV is the repo's own data, and where it came from isn't recorded, so the marks and the level of each tech in a pair are checked against it, not against the game.

### Decisions (2026-12-16)

- **The Breed field shows "(Special)" for sub breeds 20–22,** such as "Dino / (Special)". These are each main breed's three special breeds, such as Geisha, Gallop, and Smiley for Dino, and the game has no family name for them. The repo owner chose it: the parentheses keep it from reading as a breed name, as the viewer already does with "(Red)" and "(-2 weeks)". `GLOSSARY.md` calls them special breeds.
- **The viewer keeps its color tags,** at the repo owner's choice, though the game has none. Nine sub breed 22 names share their name with another of the main breed's special breeds, such as "Bikini" for both Golem / Special1 and Golem / Special3. The viewer shows the Special3 one as "Bikini (Red)", and a table comment says the game shows no color.
- **Two tech names keep a readable form,** at the repo owner's choice, each with a table comment. The game fits Naga's Drill Assault into twelve characters as "DrillAssault", and spells Plant's Steady Jab "Steady jab". `techs.csv` keeps them the same way, and also keeps Disk's basic "Twist Assault", which the game writes "TwistAssault".
- **"Magic Banana" follows the game.** It also fits in twelve characters, where "Magical Banana" wouldn't, but it's a name in its own right rather than a squeezed one.
- **"Gia" stays,** and so does its table comment. The game's encyclopedia names Henger / Golem "Gia".
- **Worm has two techs named Pierce in the game:** the basic one at index 1, which the range table puts at range 2, and the learnable Heavy1 at range 3. Neither has another name, so `techs.csv` keeps "Pierce" for both and the images keep their range in `worm-pierce2-p.png` and `worm-pierce3-p.png`. Its Pierce-Throw note, which said the code calls it Throw, went with the fix.
- **`techs.csv`'s basic1 and basic2 follow the game's order,** at the repo owner's request. For Suezo and Hare the CSV had them the other way round, with the range 1 tech first. Now Spit is Suezo's basic1 and Tail Assault its basic2, and Spin Kick is Hare's basic1 and 1-2 Punch its basic2. With that, all 240 techs in the CSV sit at the game's range for their slot.
- **`techs.csv` spells every tech as the viewer does,** at the repo owner's request: Bite-Throw, Claw-Punch, One-Two, Grab-Throw, and Magic Banana, and for Hare's basic, 1-2 Punch. Its images and their resource names follow, so `dino-throw-p.png`, `nya-throw-p.png`, `ape-magicalbanana-i.png`, and `hare-2punch-p.png` are now `dino-bitethrow-p.png`, `nya-grabthrow-p.png`, `ape-magicbanana-i.png`, and `hare-12punch-p.png`. Tiger's and Golem's image names already fit.
- **Monol / Special3 is "Scribble",** at the repo owner's request. The game's monster table has no Monol / Special3, but its encyclopedia has a Scribble entry between Monol's Sky and Naga's first entry, and its tech-set table (`SDATA_MONSTER_WAZA.csv` in the extracted copy) has 232 entries: the monster table's 231 pairs and Monol / Special3. So the viewer names 232 pairs, and a table comment says why Scribble is there.
- **`Breed`'s `Unk1`–`Unk3` are now `Special1`–`Special3`,** at the repo owner's request, since they're the special breeds. A main breed of 20–22, which the game never has, now shows as "Special1" to "Special3", and the placeholder tech names for one read "??? SPECIAL1 ???" and so on. `Breed.Special1` and the tech slot `TechSlot.Special1` share a name but are different enums.
- **The Breed field shows "???" for a value outside 0–22,** at the repo owner's request, on either side, such as "??? / Dino", where it showed a bare number such as "99 / Dino". The Breed Name field already showed "???" for one. Tests pin it for -1, 23, and 255.
- **"???" now marks every value the viewer can't make sense of** (2026-12-17), at the repo owner's request, so a question mark always means unknown. This replaces the placeholders above and in Checks: a pair the game doesn't have shows "???" rather than "??", tech names for a main breed with no row show "???" rather than "N / A", and a main breed of 20–22 shows "???" in the Breed field and for its tech names, whose placeholder rows are gone. A month the game doesn't use shows "???" in place of the month only, such as "2w ??? 1000", where it blanked the whole date. "---" still means no reading, and "(Special)" a known sub breed with no family name.

### Names changed (2026-12-16)

Breed names, as main / sub breed:

- Dino / Pixie: Valentino → Tyrantino
- Golem / Worm: Magma → Magna
- Suezo / Hare: Gamba → Woody
- Monol / Monol: Monolith → Monol
- Monol / Special1: Two-Tone → Two Tone
- Monol / Special3: ?? → Scribble
- Naga / Tiger: Strike Lipper → Striker
- Naga / Pixie: Diana Lipper → Liper
- Naga / Worm: Terror Scissors → Gaia
- Naga / Jell: Aqua Scissors → Cutter
- Naga / Hare: Edge Hog → Edgy
- Naga / Gali: Bazra → Bazula
- Naga / Monol: Red Eye → Boxer
- Naga / Plant: Jungle → Jungler
- Dragon / Golem: Jihad → Armadragon
- Nya / Pixie: Mamma Nya → Mama Nya
- Nya / Jell: Nyamix → Nya Mix

Tech names:

- Dino Heavy2: Throw → Bite-Throw
- Golem Hit2: Claw Punch → Claw-Punch
- Tiger Heavy1: One/Two → One-Two
- Worm Heavy2: Throw → Pierce-Throw
- Nya Special2: Throw → Grab-Throw
- Ape Special2: Magical Banana → Magic Banana

### Basic techs (2026-12-16)

Each main breed's two basic techs, in the game's order and spelling, for a future feature that shows a monster's techs. They aren't in the tables. The marks are from `art/techs/techs.csv`, since the game's text doesn't give them.

- Dino: Punch (P), Tackle (P)
- Golem: Brow Hit (P), Kick (P)
- Tiger: Bite (P), Scratch (P)
- Pixie: Scratch (P), Kick (P)
- Worm: Bite (P), Pierce (P)
- Jell: Stab (P), Whip (P)
- Suezo: Spit (P), Tail Assault (P)
- Hare: Spin Kick (P), 1-2 Punch (P)
- Gali: Scratch (P), Kick (P)
- Monol: Tackle (P), Body Slam (P)
- Naga: Flick (P), Belly Punch (P)
- Plant: Slap (P), Jab (P)
- Dragon: Head Butt (P), Scratch (P)
- Magic: Punch (P), Kick (P)
- Henger: Punch (P), Laser (I)
- Nya: Punch (P), Kick (P)
- Ape: Punch (P), Throw (P)
- Ghost: Hammer (P), Tackle (P)
- Doodle: Whip (P), Head Butt (P)
- Disk: Flip Assault (P), Twist Assault (P). The game writes "TwistAssault" to fit twelve characters.

### Checks (2026-12-16)

- **Beyond table data,** the branch changes `FormatBreed`, which the ticket allows, for sub breeds 20–22 and for values outside 0–22, and, as recorded in Decisions, the names of `Breed`'s special values and of four image resources. No other code changes.
- `Golden/Lookups.txt` changes in exactly the 23 names listed above and the 30 placeholder tech names for a main breed of 20–22, and nothing else.
- **The decoding script, run again on the finished change:**
  - The viewer has the game's name for every breed and tech except the decisions above: the nine color tags, Drill Assault, and Steady Jab. It names exactly the 232 pairs in the game's tech-set table, and gives "??" for every other one.
  - All 240 techs in `techs.csv` have the game's name, slot, and range, except the readable Drill Assault, Steady Jab, and Twist Assault. Each image is named after its tech and mark, except Worm's two Pierce images, which carry their range.
- **Every tech image's color matches its name and mark:** all 240 were sorted by counting their yellow and green pixels. Yellow ones end in `-p` and are (P) in `techs.csv`, and green ones end in `-i` and are (I), except Jell's Suffocate, as its CSV note says. No image mixes the two.
- The Breed tests pin "(Special)" for sub breeds 20–22. They failed before `FormatBreed` changed and pass after.
- `dotnet build` shows 0 warnings, and `dotnet test` runs 182 tests, all passing.
- By hand, by the repo owner (2026-12-17): a monster with a changed name shows the new name in the running viewer.
