# .NET 10, shipped as one self-contained .exe

The viewer targets .NET 10, a long-term support release, and is published as a single self-contained `win-x64` .exe. Players download one file and run it, with no .NET runtime to install, and the code keeps modern C#.

## Considered Options

- **.NET Framework 4.8,** which Windows 10 and 11 already include, so the .exe would be a few hundred KB instead of tens of MB. Rejected: the code would drop to C# 7.3, losing nullable annotations, parameterless struct constructors, implicit usings, and `ApplicationConfiguration`. Also, old-style .NET Framework projects build 32-bit by default, and a 32-bit process can't read a 64-bit game's main module.
- **Framework-dependent .NET 10,** a small .exe that needs the .NET Desktop Runtime installed first. Rejected: every player would have an install step before the viewer runs.
- **.NET 11,** the newest release at the time. Rejected: it's a short-term support release, and the viewer has no need for anything newer than 10.

## Consequences

- The .exe is large: 1.3.0, self-contained on .NET 6, was about 138 MB. `EnableCompressionInSingleFile` cuts that down.
- Everything ships inside the .exe. Resources are embedded, settings such as the DPI mode are project properties rather than config files, and native libraries are bundled with `IncludeNativeLibrariesForSelfExtract`.
- `win-x64` only: a 64-bit process can read the game whether the game is 32-bit or 64-bit. 32-bit Windows isn't supported.
- In a single-file app `Assembly.Location` is empty. Use `AppContext.BaseDirectory` or `Environment.ProcessPath` for paths.
- .NET 10's support ends in November 2028. Moving to the next long-term support release before then is a retarget, not a rewrite.
