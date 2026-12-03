# .NET 10: retarget, single-file publish, display scaling, and the art folder

Status: ready-for-agent

## Problem Statement

The viewer targets .NET 6, which is out of support and gets no more security fixes. The build shows 9 warnings: 8 about nullable references, and 1 about .NET 6's end of support. A release is built with publish settings that exist only on one PC, since `*.pubxml` is gitignored, so another copy of the repo can't build the same exe.

Above 100% display scaling, hiding the embedded training panel moves the controls beside it by the wrong amount: a fixed 170 px, though everything else on the form has been scaled. The project also carries leftovers from the project template that do nothing. And the art sits inside the project folder, in `AdvancedViewer/Resources/`, in folders such as `Pixie_Techs`.

## Solution

Retarget to .NET 10, the long-term support release chosen in ADR 0001, and fix every warning. Put the publish settings in the csproj, so a release is `dotnet publish -c Release` and gives one self-contained exe. Make the viewer per-monitor DPI aware, and scale the embedded training panel's shift by the form's DPI. Remove the template leftovers. Move the art to a top-level `art/` folder, with the techs grouped by main breed.

## User Stories

1. As a player, I want the viewer to run on a supported .NET, so that it keeps getting security fixes.
2. As a player, I want one exe that I download and run with nothing to install, so that I can start using the viewer right away.
3. As a player with display scaling above 100%, I want the controls beside the embedded training panel to line up when I hide or show it, so that the window looks right.
4. As a player with monitors at different scaling, I want the viewer to stay sharp when I drag it between them, so that its text is easy to read.
5. As the repo owner, I want a release to be one command, so that any copy of the repo builds the same exe.
6. As a contributor, I want a build with no warnings, so that a new warning stands out.
7. As a contributor, I want the project free of template leftovers, so that everything in it is there for a reason.
8. As the repo owner, I want the art in a top-level folder grouped by main breed, so that I can find each image and rename the tech images later.

## Implementation Decisions

### Runtime and warnings

- **Target `net10.0-windows`,** as ADR 0001 records.
- **No `global.json`.** Any SDK from 10 up builds the project, and the target framework sets the C# version, so a newer SDK builds the same code.
- **Each warning gets a real fix:** no `!`, no `#pragma`, and no suppressions in the csproj. Any new warnings .NET 10 adds get fixed in the same way.
  - `_mrpw` gets the smallest change that makes it non-null, since reading the game's memory will be reworked later.
- **`TreatWarningsAsErrors` stays off.** It would block Debug builds while a change is half done.

### Publishing

- **The publish settings go in the csproj's main `PropertyGroup`, with no conditions:** `RuntimeIdentifier` `win-x64`, `PublishSingleFile`, `PublishSelfContained`, `EnableCompressionInSingleFile`, and `IncludeNativeLibrariesForSelfExtract`. Without the last one, some native DLLs land beside the exe.
- **`PublishSelfContained` rather than `SelfContained`:** only `publish` bundles the runtime, so Debug builds stay small.
- **The Debug exe moves** to `bin/Debug/net10.0-windows/win-x64/`, since setting a runtime identifier adds it to the output path.
  - Rejected: **limiting these settings to Release builds.** That keeps the old Debug path, but Debug and Release would then build differently.
- **No trimming.** Windows Forms doesn't support it.

### Display scaling

- **PerMonitorV2,** set with `<ApplicationHighDpiMode>` in the csproj. The viewer stays sharp on every monitor and lays out again when it's dragged to a monitor with different scaling.
  - Rejected: **SystemAware,** today's default. It lays out once for the main monitor's scaling, and Windows stretches the window into a blur on a monitor with different scaling.
- **The embedded training panel's shift is scaled by the form's current DPI.** The 170 px was measured at 100%, and scaling it keeps the controls lined up at every scaling level, including after moving to another monitor.
  - Rejected: **a `TableLayoutPanel` or `FlowLayoutPanel`.** Every control sits directly on the form, so this would mean rebuilding most of the main window's layout, and for this bug it does nothing the scaled shift doesn't.
- **The window keeps its size when the panel is hidden,** as it does today.

### Template leftovers

- **Removed:**
  - `using` directives that nothing uses, and those the implicit usings already cover.
  - `Properties/Settings.settings` and its designer file: empty and never read.
  - `ProduceReferenceAssembly` in the csproj, which does nothing for an exe.
  - The 20 `<Folder Include>` lines in the csproj, which only affect how Solution Explorer shows the folders.
  - `<Content Include="Resources\HollyIcon.ico" />` in the csproj, which copies nothing. The exe's icon comes from `ApplicationIcon`, and the title bar's comes from the form's `.resx`.
  - The project template's comment in `Program.cs` about where to set DPI settings.
- **Kept:**
  - The Octokit package, which the update check still needs.
  - The tech images in `Resources.resx`, kept for a later feature.

### The art folder

- **The layout:**
  - `art/techs/<main breed>/`, in lowercase to match the file names, such as `art/techs/pixie/pixie1.png`.
  - `art/icon/HollyIcon.ico`.
  - `art/WarningIcon.png`.
- **The files keep their names,** and so do their resource names in `Resources.resx`. Only the folders are renamed: `Pixie_Techs` becomes `techs/pixie`.
- **The files are moved with `git mv`,** so their history follows them.

## Testing Decisions

- There are no automated tests yet, so each ticket is checked by hand, mostly with the game running. The results go in the ticket's Comments.
- To check the update notice, temporarily set the viewer's version below the latest release. Don't commit that change.

## Out of Scope

- Renaming each tech image after its tech. That waits until the tech names are known.
- Shrinking the window when the embedded training panel is hidden.
- Replacing Octokit or changing the update check.
- Making the title bar's icon read `HollyIcon.ico`. The form keeps its own copy, so replacing the `.ico` changes only the exe's icon.
- Automated tests and a `global.json`.
- A version bump or a release.
