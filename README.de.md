[English](README.md) · **Deutsch** · [Español](README.es.md) · [Français](README.fr.md)

# HS-HEIC2JPG

HEIC/HEIF-Fotos (z. B. vom iPhone) unter Windows in JPG umwandeln – per Drag & Drop, lokal und **mit allen EXIF-Daten** (Aufnahmedatum, Kamera, Objektiv, GPS). Ein portables ImageMagick ist enthalten; es muss nichts weiter installiert werden.

<p>
  <img src="docs/screenshot-de-hell.png" alt="HS-HEIC2JPG in heller Darstellung" width="49%">
  <img src="docs/screenshot-de-dunkel.png" alt="HS-HEIC2JPG in dunkler Darstellung" width="49%">
</p>

## Funktionen

- Fotos oder ganze Ordner (samt Unterordnern) ins Fenster ziehen und umwandeln
- EXIF-, XMP- und Farbprofildaten bleiben erhalten; Hochkant-Fotos werden richtig gedreht
- JPG erhält Erstell- und Änderungsdatum des Originals
- Ausgabe in den Ordner des Originals (Standard) oder einen frei wählbaren Ordner
- JPG-Qualität in vier verständlichen Stufen (Niedrig bis Sehr hoch)
- Vorhandene JPGs werden übersprungen; Abbruch jederzeit ohne halbe Dateien
- Oberfläche und Installation in Deutsch, Englisch, Spanisch und Französisch – folgt der Windows-Sprache, jederzeit umstellbar
- Helle und dunkle Darstellung (folgt standardmäßig Windows), Windows-Kontrastdesigns
- Barrierefrei: Mindestkontrast nach WCAG 2.1 AA, Schrift folgt der Windows-Textgröße, vollständig per Tastatur bedienbar
- Kommandozeilen-Skript `HEIC2JPG_loc.ps1` für die Umwandlung ganzer Ordner ohne Oberfläche

## Download und Installation

Voraussetzung: Windows 10 oder 11 (64 Bit). Die benötigte .NET-Framework-Version 4.8 ist in Windows enthalten.

Unter [**Releases**](https://github.com/Kassi65/HS-HEIC2JPG/releases/latest) gibt es:

| Datei | Beschreibung |
|---|---|
| `HS-HEIC2JPG_Setup.exe` | Installationsprogramm (empfohlen). Installiert ohne Administratorrechte für den aktuellen Benutzer, wahlweise (mit Adminrechten) für alle Benutzer; Startmenü-Eintrag, Deinstallation über *Einstellungen › Apps*. |
| `HS-HEIC2JPG.zip` | Portable Version: entpacken und `HS-HEIC2JPG.exe` starten. Der Ordner `ImageMagick` muss daneben liegen bleiben. |

> **Hinweis zu SmartScreen:** Programm und Setup sind nicht digital signiert. Windows meldet beim ersten Start daher eventuell „Der Computer wurde durch Windows geschützt“. Starten über *Weitere Informationen › Trotzdem ausführen*.

## Bedienung

1. HEIC-Fotos oder Ordner ins Fenster ziehen (oder auf die Ablagefläche klicken).
2. Speicherort wählen – Standard ist der Ordner des Originals.
3. Optional JPG-Qualität und „vorhandene JPGs überschreiben“ einstellen.
4. **In JPG umwandeln** klicken.

| Stufe | Dateigröße* | Einsatz |
|---|---|---|
| Niedrig | ca. 1/3 | kleinste Dateien, Verluste bei genauem Hinsehen |
| Mittel | ca. 1/2 | E-Mail und Web |
| Hoch | ca. 2/3 | kaum sichtbarer Unterschied |
| Sehr hoch | 100 % | kein sichtbarer Unterschied zum Original (Standard) |

\* bezogen auf „Sehr hoch“, gemessen an einem 12-MP-iPhone-Foto

Kommandozeile (ein Ordner, mit Log-Datei):

```powershell
.\HEIC2JPG_loc.ps1 -Source 'D:\Fotos\iPhone' -Recurse -Quality 92
```

Weitere Hinweise stehen in der [ReadMe.de.txt](ReadMe.de.txt), die auch dem Programm beiliegt.

## Selbst bauen

Benötigt: ein aktuelles [.NET SDK](https://dotnet.microsoft.com/download) (getestet mit .NET 10) und für das Setup [Inno Setup 6](https://jrsoftware.org/isinfo.php) (`winget install JRSoftware.InnoSetup --scope user`).

```powershell
.\build.ps1
```

Das Skript lädt beim ersten Lauf das portable ImageMagick von GitHub (Prüfung per SHA256), baut die App und erzeugt in `dist\` den Programmordner, das ZIP und das Setup. Name und Version werden nur in `src\HEIC2JPG\HEIC2JPG.csproj` gepflegt.

## Code signing policy

Free code signing provided by [SignPath.io](https://about.signpath.io), certificate by [SignPath Foundation](https://signpath.org).

- Committers and reviewers: [Kassi65](https://github.com/Kassi65)
- Approvers: [Kassi65](https://github.com/Kassi65)

Programmdateien und Setup werden von GitHub Actions aus diesem Repository gebaut ([release.yml](.github/workflows/release.yml)) und über SignPath signiert; jede Signierung wird von Hand freigegeben.

Datenschutz: Das Programm überträgt keine Daten an andere Systeme im Netzwerk, außer der Benutzer oder die Person, die es installiert oder bedient, verlangt das ausdrücklich. (Original: „This program will not transfer any information to other networked systems unless specifically requested by the user or the person installing or operating it.“)

## Lizenz

HS-HEIC2JPG steht unter der [MIT-Lizenz](LICENSE.txt) – © 2026 HubeSoft.

Die Pakete enthalten unverändert das portable [ImageMagick](https://imagemagick.org) 7.1.2-36 ([ImageMagick-Lizenz](https://imagemagick.org/license/)). `magick.exe` enthält fest eingebundene Bibliotheken unter eigenen Lizenzen, u. a. libheif und libde265 (LGPL) sowie cairo (MPL); vollständige Liste, Lizenztexte und Quellen in `ImageMagick\NOTICE.txt` im Paket. HS-HEIC2JPG ruft `magick.exe` nur als eigenständiges Programm auf.

Programmseite: [hubesoft.de/projekte/hs-heic2jpg](https://hubesoft.de/projekte/hs-heic2jpg/)
