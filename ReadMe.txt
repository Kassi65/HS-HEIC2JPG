HS-HEIC2JPG 1.3.1
=================
HubeSoft – MIT License

Converts HEIC/HEIF photos (e.g. from an iPhone) to JPG. The EXIF data
(capture date, camera, lens, GPS and so on) are kept.

Installation
------------
Requirement: Windows 10 or 11 (64-bit).

With the installer (recommended):
  Run HS-HEIC2JPG_Setup.exe and follow the wizard. Administrator rights
  are not required. HS-HEIC2JPG then appears in the Start menu; remove it
  via Windows Settings > Apps.

Note on Windows SmartScreen:
  The program and the installer are not digitally signed, so Windows may
  report "Windows protected your PC" or "Unknown publisher" on first start.
  Choose "More info" > "Run anyway".

Without installation (portable):
  Extract the ZIP file and double-click HS-HEIC2JPG.exe. Do not delete or
  move the folder "ImageMagick" - it must stay next to HS-HEIC2JPG.exe.

Usage
-----
1. Drag HEIC photos or whole folders into the window (folders are searched
   including subfolders). Alternatively use "Add photos …" or drop photos
   directly onto HS-HEIC2JPG.exe.
2. Choose where to save: by default the folder of the original, or another
   folder.
3. Optionally choose the JPG quality and "overwrite existing JPGs":
     Low        smallest files (about 1/3), losses visible on close look
     Medium     good for e-mail and the web (about 1/2 of the file size)
     High       barely visible difference (about 2/3 of the file size)
     Very high  no visible difference from the original (default)
   The sizes are relative to "Very high".
4. Click "Convert to JPG".

Notes
-----
- Existing JPGs are not overwritten by default; they are skipped.
- Portrait photos are rotated correctly.
- The JPG file gets the creation and modification date of the original.
- Double-clicking a row opens the folder in Explorer; Del removes selected
  entries from the list.
- The conversion can be cancelled at any time; no half-written files remain.
- Menu "Language": "Same as Windows" (default) follows the Windows display
  language (German, English, Spanish or French, otherwise English). The
  change takes effect immediately and is saved. The start parameter
  /lang:de, /lang:en, /lang:es or /lang:fr applies to that start only.
- Menu "Appearance": "System" (default) follows the Windows light/dark app
  mode; alternatively "Light" or "Dark".
  The choices are stored in
  %APPDATA%\HubeSoft\HS-HEIC2JPG\einstellungen.ini
- Keyboard: Alt shows the access keys (e.g. Alt+V to convert, Alt+A for the
  Appearance menu); Tab moves between fields.
- Accessibility: the font follows the Windows "Text size" setting (at least
  10 pt), all text meets the WCAG 2.1 AA minimum contrast. Windows contrast
  themes are applied.

Command line
------------
For advanced users, HEIC2JPG_loc.ps1 is included. It converts a whole
folder without a user interface and writes a log file there:
  .\HEIC2JPG_loc.ps1 -Source 'D:\Photos\iPhone' -Recurse -Quality 92
Messages follow the Windows language, or choose it with
-Language de|en|es|fr. The German parameter names (-Quelle, -Qualitaet,
-Rekursiv, -Sprache) work as well.
It uses the same bundled ImageMagick and therefore also has to stay next to
the folder "ImageMagick".

License
-------
HS-HEIC2JPG: MIT License, Copyright (c) 2026 HubeSoft (see LICENSE.txt).
Includes ImageMagick 7 (ImageMagick licence, see ImageMagick\LICENSE.txt).

Third-party components
----------------------
The portable ImageMagick 7.1.2-36 Q16 x64 (ImageMagick\magick.exe) from
https://imagemagick.org is included unmodified, obtained from
  https://github.com/ImageMagick/ImageMagick/releases/tag/7.1.2-36
magick.exe contains statically linked libraries under their own licences,
among others libheif and libde265 (HEIC decoding), glib, fribidi, libraw
and liblzma under the GNU LGPL and cairo under the Mozilla Public License.
Complete list, versions and licence texts: ImageMagick\NOTICE.txt.
The source code of these libraries is available in the repositories named
there under https://github.com/ImageMagick (exact revisions in NOTICE.txt).
HS-HEIC2JPG only calls magick.exe as a separate program; the MIT License of
HS-HEIC2JPG does not apply to ImageMagick.

Version history
---------------
1.3.1  Command-line script: the parameter names are now English (the German
       names still work); no more error message on other Windows languages.
1.3.0  User interface, installer and documentation in German, English,
       Spanish and French.
1.2.1  Fixed a crash when removing selected photos from the list.
1.2.0  New design: coloured header, drop area for photos, clearer list with
       status colours, consistent alignment.
1.1.0  Menu bar with Appearance and About; JPG quality in steps; improved
       accessibility (contrast, font size, keyboard); installer;
       command-line script in the package.
1.0.0  First version.
