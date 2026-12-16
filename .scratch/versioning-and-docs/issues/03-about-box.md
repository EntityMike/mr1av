# 03: Make the About box a real window with working links

Status: resolved

Blocked by: 01, 02

Parent: [spec](../spec.md)

## What to build

Replace the About message box with `AboutBox`, a small fixed-size window that the "?" button opens.

- **The window:**
  - Titled "About MR1 Advanced Viewer" and centered on the main window.
  - No icon, no minimize or maximize button, and no taskbar button of its own.
  - It has to be closed before the main window can be used again, as today's message box does. The main window keeps updating behind it.
- **In this order, top to bottom:**
  1. "MR1 Advanced Viewer 1.3.0", in bold.
  2. "Shows your monster's hidden stats while you play Monster Rancher 1 DX."
  3. "© 2022 EntityMike · Code: GPL-3.0 license"
  4. Four links, each opening in the default browser:
     - "Help and changelog": `https://github.com/EntityMike/mr1av`
     - "Support": `https://discord.gg/8bgNyFBvHp`
     - "Get Monster Rancher 1 & 2 DX on Steam": `https://store.steampowered.com/app/1716120/Monster_Rancher_1__2_DX/`
     - "MR2AV, the Advanced Viewer for Monster Rancher 2": `https://github.com/Lexichu/mr2av_repo`
  5. "Not affiliated with or endorsed by Koei Tecmo. Monster Rancher is theirs."
  6. "Enjoy!"
  7. An **OK** button.
- **Closing it:** OK, Enter, and Esc each close it. Focus starts on OK, not the first link, so Enter doesn't open the browser.
- **The name, version, description, copyright, and repo page come from `ToolDetails`.** Don't write them out again.
- **Links open through ticket 02's shared method.**
- **The window sizes itself to its text,** so nothing is cut off at any display scaling.
- **A label or link with `&` in its text** needs the `&` escaped or mnemonics turned off, or WinForms hides it and underlines the next character.
- **No picture and no thanks.** The thanks move to the README in ticket 04.
- **Remove** the old message box and its text, including the expired Discord invite.

## Acceptance criteria

- [x] `dotnet build` shows no warnings and `dotnet test` passes.
- [x] The old invite, `dfdvXxFHBz`, appears nowhere in the code.
- [x] By hand: the About box shows the seven parts in order, with the "&" in the Steam link visible.
- [ ] By hand: nothing is cut off or overlapping at 100%, 125%, and 150% display scaling.
- [x] By hand: each of the four links opens the right page.
- [x] By hand: OK, Enter, and Esc each close it.
- [x] By hand, with the game running: the main window's values keep updating while the About box is open.

## User stories covered

3, 4, 5

## Comments

### Decisions (2026-12-15)

- **The links carry their addresses in `LinkData`** and share one click handler.
- **The window sizes itself with `AutoSize`,** set to grow and shrink, rather than to a size worked out in code. WinForms fits the window to the text column, and fits it again when the window moves to a monitor with different scaling.
- **It scales by font, as the main window does,** with the same 7 × 15 base. It sets no font in code, since Segoe UI 9 is already .NET 10's default. The name is the window's font in bold, set in code, so the font isn't named a second time.
- **The not-affiliated line is one line,** no wider than the description: at 100% it measures 391 px, against 392.
- **No new tests.** The About box is layout only, and the spec names no test for it. `ToolDetailsTests` already holds the details it shows to the file's.

### Checks (2026-12-15)

- `dotnet build` shows 0 warnings, and `dotnet test` runs 153 tests, all passing.
- `dfdvXxFHBz` appears in no `.cs`, `.csproj`, or `.resx` file. The README still has it; ticket 04 rewrites it.
- **In-process, at 100% scaling,** with the About box opened off-screen from a scratch program and drawn to a picture: the title reads "About MR1 Advanced Viewer", and the seven parts are in order with the "&" visible. Each label's width matches its measured text, so nothing is cut off, and the window fits the text with a 12 px margin. It has no icon, no minimize or maximize button, and no taskbar button. Focus starts on OK, and Enter and Esc each close it. Each link holds the ticket's address.
- **Checked by the repo owner:** clicking OK closes the box, each of the four links opens the right page, and the main window's values keep updating behind the box with the game running.
- **Not checked yet:** 125% and 150% scaling. The repo owner will check it before the 1.4.0 release.
