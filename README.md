**English** · [Deutsch](README.de.md) · [Español](README.es.md) · [Français](README.fr.md)

# HS-HEIC2JPG

Convert HEIC/HEIF photos (e.g. from an iPhone) to JPG on Windows – by drag & drop, locally and **with all EXIF data** (capture date, camera, lens, GPS). A portable ImageMagick is included; nothing else needs to be installed.

<p>
  <img src="docs/screenshot-en-hell.png" alt="HS-HEIC2JPG in light appearance" width="49%">
  <img src="docs/screenshot-en-dunkel.png" alt="HS-HEIC2JPG in dark appearance" width="49%">
</p>

## Features

- Drag photos or whole folders (including subfolders) into the window and convert them
- EXIF, XMP and colour profile data are kept; portrait photos are rotated correctly
- The JPG keeps the creation and modification date of the original
- Output next to the original (default) or into any folder
- JPG quality in four plain levels (Low to Very high)
- Existing JPGs are skipped; cancel at any time without leaving half-written files
- User interface and installer in German, English, Spanish and French – follows the Windows language, switchable at any time
- Light and dark appearance (follows Windows by default), Windows contrast themes
- Accessible: WCAG 2.1 AA minimum contrast, font follows the Windows text size, fully keyboard operable
- Command-line script `HEIC2JPG_loc.ps1` for converting whole folders without a user interface

## Download and installation

Requirement: Windows 10 or 11 (64-bit). The required .NET Framework 4.8 is part of Windows.

Available under [**Releases**](https://github.com/Kassi65/HS-HEIC2JPG/releases/latest):

| File | Description |
|---|---|
| `HS-HEIC2JPG_Setup.exe` | Installer (recommended). Installs without administrator rights for the current user, optionally (with admin rights) for all users; Start menu entry, uninstall via *Settings › Apps*. |
| `HS-HEIC2JPG.zip` | Portable version: extract and run `HS-HEIC2JPG.exe`. The folder `ImageMagick` must stay next to it. |

> **SmartScreen note:** Program and setup are not digitally signed. Windows may report “Windows protected your PC” on first start. Choose *More info › Run anyway*.

## Usage

1. Drag HEIC photos or folders into the window (or click the drop area).
2. Choose where to save – by default the folder of the original.
3. Optionally set the JPG quality and “overwrite existing JPGs”.
4. Click **Convert to JPG**.

| Level | File size* | Use |
|---|---|---|
| Low | about 1/3 | smallest files, losses visible on close inspection |
| Medium | about 1/2 | e-mail and web |
| High | about 2/3 | barely visible difference |
| Very high | 100 % | no visible difference from the original (default) |

\* relative to “Very high”, measured on a 12 MP iPhone photo

Command line (one folder, with log file):

```powershell
.\HEIC2JPG_loc.ps1 -Source 'D:\Photos\iPhone' -Recurse -Quality 92
```

Further notes are in [ReadMe.txt](ReadMe.txt), which also ships with the program.

## Build it yourself

Required: a current [.NET SDK](https://dotnet.microsoft.com/download) (tested with .NET 10) and, for the setup, [Inno Setup 6](https://jrsoftware.org/isinfo.php) (`winget install JRSoftware.InnoSetup --scope user`).

```powershell
.\build.ps1
```

On first run the script downloads the portable ImageMagick from GitHub (verified by SHA256), builds the app and creates the program folder, ZIP and setup in `dist\`. Name and version are maintained only in `src\HEIC2JPG\HEIC2JPG.csproj`. Source code identifiers and comments are in German.

## Code signing policy

Free code signing provided by [SignPath.io](https://about.signpath.io), certificate by [SignPath Foundation](https://signpath.org).

- Committers and reviewers: [Kassi65](https://github.com/Kassi65)
- Approvers: [Kassi65](https://github.com/Kassi65)

Program files and setup are built from this repository by GitHub Actions ([release.yml](.github/workflows/release.yml)) and signed through SignPath; every signing request is approved manually.

Privacy policy: This program will not transfer any information to other networked systems unless specifically requested by the user or the person installing or operating it.

## License

HS-HEIC2JPG is licensed under the [MIT License](LICENSE.txt) – © 2026 HubeSoft.

The packages contain the portable [ImageMagick](https://imagemagick.org) 7.1.2-36 unmodified ([ImageMagick licence](https://imagemagick.org/license/)). `magick.exe` contains statically linked libraries under their own licences, among others libheif and libde265 (LGPL) and cairo (MPL); the complete list, licence texts and sources are in `ImageMagick\NOTICE.txt` in the package. HS-HEIC2JPG only calls `magick.exe` as a separate program.

Program page: [hubesoft.de/projekte/hs-heic2jpg](https://hubesoft.de/projekte/hs-heic2jpg/)
