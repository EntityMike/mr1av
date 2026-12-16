# 05: Say where the art came from, and that the license doesn't cover it

Status: ready-for-agent

Parent: [spec](../spec.md)

## What to build

The tech images and the Holly icon in `art/` come from Monster Rancher 1 DX's game files and belong to Koei Tecmo, but nothing says so, and the repo's GPL-3.0 license reads as covering them.

- **`art/README.md`:**
  - What's in `art/`: the tech images in `art/techs/`, one folder per main breed, and `art/icon/HollyIcon.ico`, the viewer's icon.
  - That they come from Monster Rancher 1 DX's game files, and that they belong to Koei Tecmo.
  - That the repo's license doesn't cover them.
  - That the tech images are embedded in the viewer for a later feature, and only the icon shows today.
- **A note at the end of `LICENSE`,** below the GPL-3.0 text, which is left as it is: the files in `art/` aren't covered by this license, with a pointer to `art/README.md`.
- **The README's "Not affiliated with Koei Tecmo" section:** one line beside its sentence about the code's license, saying that the images in `art/` come from the game, belong to Koei Tecmo, and aren't under the GPL-3.0 license.
- **No ADR.** It's written with the feature that uses the tech images.

## Acceptance criteria

- [ ] `art/README.md` covers each point above.
- [ ] `LICENSE`'s GPL-3.0 text is unchanged, and the note follows it.
- [ ] The README's line links to `art/README.md`.

## User stories covered

15

## Comments
