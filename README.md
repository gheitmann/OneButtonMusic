# OneButtonMusic

## Original project

- Original repository: https://svn.code.sf.net/p/mp-plugins/code/trunk/plugins/OneButtonMusic/
- Original author(s): Helmut Wahrmann (hwahrmann)
- Licence: No licence file was found in the original repository; all rights remain with the author.
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

One Button Music plugin for MediaPortal 1.39 (x86 and x64).

Ported to **MediaPortal 1.39** and built for **x86 and x64**. The plugin assembly is
AnyCPU, so the same DLL runs in both clients.

## Installation

Ready-made package: `dist/OneButtonMusic.mpe1` - install it from MediaPortal Configuration via
*Extensions -> File -> Install package*.

## Building

Requirements: Visual Studio Build Tools (MSBuild) and a MediaPortal 1.39
installation (`C:\Program Files\Team MediaPortal\MediaPortal` for the 64-bit
client, the x86 installation path for the 32-bit client).

```
msbuild OneButtonMusic/OneButtonMusic.csproj /t:Rebuild /p:Configuration=Release /p:Platform=AnyCPU ^
  /p:MediaPortalInstallPath="C:\Program Files\Team MediaPortal\MediaPortal\"
```

## Status

* builds against MediaPortal 1.39 (Release) with 0 errors
* process plugin starts in the x64 and x86 MediaPortal 1.39 test clients
* package passes release preflight and portable client start smoke test
* startup autoplay functional fixture passes in the x64 and x86 clients
  (`autoplayonstart=yes`, `autoplayonstartparm=load folder`: folder scan logs
  `OneButtonMusic: Added 2 songs from folder <path>` for two WAV fixtures)

Origin and licence: see `NOTICE.md`.
