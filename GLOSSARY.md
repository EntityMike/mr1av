# MR1 Advanced Viewer

A Windows tool that shows a Monster Rancher 1 DX player their monster's hidden stats and other game data while they play, by reading the running game's memory.

## The game

**Active monster**:
The monster currently on the player's ranch. Everything the viewer shows about a monster is about this one.
_Avoid_: Current monster, main monster

**Frozen monster**:
A monster the player has put in the freezer. The viewer doesn't show frozen monsters yet.
_Avoid_: Stored monster, saved monster

**Monster name**:
The name the player gave their monster.
_Avoid_: Name alone, when the breed is meant

**Breed**:
A monster's kind, made of a **main breed** and a **sub breed**, such as Pixie / Dragon.
_Avoid_: Monster type, species, race

**Tech**:
A move a monster uses in battle. Which techs a monster can learn depends on its main breed.
_Avoid_: Skill (that's one of the monster's stats), attack, move

## The viewer

**Embedded training panel**:
The training section inside the main window, which the player shows or hides with its checkbox.
_Avoid_: Embedded training (without "panel"), training box

**Training Calculator**:
The separate window that the Training button opens, just below the main window.
_Avoid_: Popout, training popup, training window

**Update notice**:
The link in the main window that says a newer release is out and opens its download page. It shows only when there is one.
_Avoid_: Warning icon, version warning, update popup

**About box**:
The small window the "?" button opens, saying what the viewer is and where to get help.
_Avoid_: Help box, About/Help
