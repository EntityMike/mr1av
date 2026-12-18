# MR1 Advanced Viewer

MR1 Advanced Viewer shows you your monster's hidden stats while you play Monster Rancher 1 DX. It reads them from the running game, along with your money, the game date, and your monster's chances of learning a tech at each training location. Keep it open beside the game, and it updates as you play. Enjoy!

## Download

Download `MR1AdvancedViewer.exe` from the [latest release](https://github.com/EntityMike/mr1av/releases/latest). It's the whole viewer: there's nothing to install, so put it anywhere and run it.

What's changed in each release is in the [changelog](CHANGELOG.md).

## Requirements

- 64-bit Windows 10 or Windows 11. .NET doesn't need to be installed, since the viewer carries its own.
- Monster Rancher 1 DX on [Steam](https://store.steampowered.com/app/1716120/Monster_Rancher_1__2_DX/), game version 1.0.0.2. That's the version the viewer was tested on. Other versions may work, but haven't been tested.

The viewer is for Monster Rancher 1 DX only. For Monster Rancher 2, see [MR2AV, the Advanced Viewer for Monster Rancher 2](https://github.com/Lexichu/mr2av_repo).

## What it shows

**Your monster:**

- Main and sub breed, and in-game breed name
- Age and remaining lifespan
- LIF, POW, DEF, SKI, SPD, and INT, and their total
- Potential, seriousness, and guts rate (will rate)
- Spoil, fear, and loyalty
- Stress, fatigue, and life index

**The game:**

- Money and game date

**Training,** for each training location:

- Chance of learning a level 1 tech, and a level 2 or special tech
- The stat the chance is based on (Training Calculator only)
- Tech names, with (P) for POW or (I) for INT (Training Calculator only)
- Tech types (Training Calculator only)

## How to use it

Start Monster Rancher 1 DX and the viewer, in either order. The viewer finds the game by itself, and shows your monster once it has.

### Good to know

- **Game State,** at the bottom right of the main window, says whether the viewer has found the game:
  - **Not Detected:** the viewer can't find the game, such as when it isn't running.
  - **Detected; Running:** the viewer has found the game and is showing what it reads.
- **`---` in a box** means the game isn't detected, or that value couldn't be read.
- **Monster name, player name, fame, and stat gains always show `---`** for now. The viewer doesn't read them yet.
- **The embedded training panel and the Training Calculator:** the checkbox beside the **Training** button shows or hides the embedded training panel, and the button opens the Training Calculator. You can use both at once.

## Gotchas

### "Windows protected your PC"

The first time you run the viewer, Windows may show a blue box saying "Windows protected your PC". That's because the .exe isn't signed, not because anything's wrong with it. To run it:

1. Click **More info**.
2. Click **Run anyway**.

### Antivirus

The viewer reads another program's memory, the game's, and some antivirus software finds that suspicious. The viewer only reads: it never changes the game's memory. If your antivirus blocks or deletes the viewer, you can add an exception for `MR1AdvancedViewer.exe` in its settings.

### Game State stays "Not Detected"

If the game is running but Game State stays **Not Detected**, the game may be running as administrator. Windows doesn't let a program read one running as administrator unless it runs as administrator too. Start the game normally, or run the viewer as administrator too (right-click it → **Run as administrator**). Antivirus can also cause this: see [Antivirus](#antivirus).

## The update notice

When the viewer starts, it asks GitHub once for the latest release. That's the only time it uses the network, and it only reads the latest release's version number from the answer. If a newer version is out, a link above Game State says so, such as "Version 1.4.0 is out: download", and opens the download page. If GitHub can't be reached, nothing happens and the viewer works as normal.

## Questions and support

Have questions about the viewer, Monster Rancher 1 or 2 DX, or other Monster Rancher games? Join us in the [Monster Rancher Discord](https://discord.gg/8bgNyFBvHp) and ask away!

## Thanks

- Koei Tecmo, for making one of my favorite franchises and re-releasing MR1+2 as DX versions
- [Monster Fenrick](https://legendcup.com), for your input and help with alpha testing
- Lexichu, whose MR2AV inspired me to make MR1AV
- The Monster Rancher community

## Not affiliated with Koei Tecmo

MR1 Advanced Viewer is a fan-made tool, not affiliated with or endorsed by Koei Tecmo. Monster Rancher is theirs.

The viewer's code is under this repo's [GPL-3.0 license](LICENSE). The images in `art/` come from the game, belong to Koei Tecmo, and aren't under the GPL-3.0 license: see [`art/README.md`](art/README.md).

## Building from source

With the .NET 10 SDK or later, run `dotnet build MonsterRancher1-AdvancedViewer.slnx` from the repo root.
