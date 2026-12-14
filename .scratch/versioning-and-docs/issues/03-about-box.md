# 03: Make the About box a real window with working links

Status: ready-for-agent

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

- [ ] `dotnet build` shows no warnings and `dotnet test` passes.
- [ ] The old invite, `dfdvXxFHBz`, appears nowhere in the code.
- [ ] By hand: the About box shows the seven parts in order, with the "&" in the Steam link visible.
- [ ] By hand: nothing is cut off or overlapping at 100%, 125%, and 150% display scaling.
- [ ] By hand: each of the four links opens the right page.
- [ ] By hand: OK, Enter, and Esc each close it.
- [ ] By hand, with the game running: the main window's values keep updating while the About box is open.

## User stories covered

3, 4, 5

## Comments
