# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Überblick

HS-HEIC2JPG (Hersteller: HubeSoft, MIT-Lizenz) wandelt HEIC/HEIF-Fotos lokal mit einem mitgelieferten portablen ImageMagick in JPG um, inkl. EXIF-Daten. Weitergegeben wird ein Installationsprogramm (Inno Setup) oder ein ZIP (portabel) mit `HS-HEIC2JPG.exe` + `ImageMagick\` + `HEIC2JPG_loc.ps1` + `LICENSE.txt` + `ReadMe[.de|.es|.fr].txt` + Sprachordner `de\`, `es\`, `fr\` – ohne Installation lauffähig. Git-Repository (für ein öffentliches GitHub-Konto; Commits mit der GitHub-noreply-Adresse, nicht der privaten E-Mail), keine automatisierten Tests.

- `src\HEIC2JPG\` – C#-WinForms-App für **.NET Framework 4.8** (in Windows 10/11 enthalten, daher keine Runtime-Installation; Ausgabetyp `WinExe` → kein Konsolenfenster). Gebaut mit dem .NET SDK im SDK-Projektformat, `LangVersion latest`.
  - `Converter.cs` – ein Aufruf von `magick.exe` pro Datei, asynchron.
  - `MainForm.cs` – komplette Oberfläche im Code (kein Designer): Menüzeile → `HeaderBanner` → Karte „Fotos“ (Werkzeugleiste + Liste bzw. `DropZone`, solange leer) → Einstellungskarte → Aktionsleiste (Status, Fortschritt, Hauptknopf). Layout über `TableLayoutPanel`, Elemente darin `Anchor = Left` (vertikal mittig) und mit einheitlicher Beschriftungsspalte, damit alles fluchtet.
  - `UiControls.cs` – selbst gezeichnete Bausteine: `CardPanel`/`CardTable` (abgerundete Karten), `HeaderBanner` (Verlauf + Logo), `DropZone` (fokussierbare Ablagefläche, Klick = Fotos wählen), `SlimProgressBar`, `SmoothListView` (doppelt gepuffert; übermalt nach `WM_PAINT` den Bereich unter der letzten Zeile, sonst zieht Windows dort Spaltenlinien).
  - `AppInfo.cs` – Name/Version/Copyright aus den Assembly-Attributen.
  - `Theme.cs` – Paletten Hell/Dunkel/Kontrastdesign, Erkennung des Windows-App-Modus (Registry `AppsUseLightTheme`), Grundschrift, dunkle Titelleiste (DWM-Attribut 20/19), `SetWindowTheme` für Liste/ComboBox, `ThemedMenuRenderer` für die Menüzeile. Die `Palette` enthält alle Flächen-/Akzentfarben (Karte, Kopfbanner, Akzent, Auswahl, Ablagefläche …) – Steuerelemente bekommen Farben nur von dort.
  - `Settings.cs` – speichert Darstellung und Sprache (`Sprache=`) in `%APPDATA%\HubeSoft\HS-HEIC2JPG\einstellungen.ini`.
  - `Texte.cs` + `Texte[.de|.es|.fr].resx` – alle Texte des Programms (neutral = Englisch).
  - `Design\` – unveränderte Kopien der Sprachbausteine aus HS-CoopDesign (`Sprache.cs`, `SprachMenu.cs`, `DesignTexte*`). Änderungen nur dort, dann hierher kopieren. `Theme.cs`/`UiControls.cs` sind dagegen ein älterer, eigener Stand (kein `Design-Abgleich.ps1`).
- `ImageMagick\` – portables ImageMagick 7.1.2-36 Q16 x64 (GitHub-Release `…-portable-Q16-x64.7z`). Nur `magick.exe` + Konfig-XMLs + Lizenzdateien; die übrigen .exe des Archivs (`identify.exe` usw.) sind je 31 MB große identische Kopien und wurden bewusst weggelassen → `magick identify …` verwenden. **Nicht im Repository** (`.gitignore`): `build.ps1` lädt das Archiv bei fehlender/abweichender Version von GitHub, prüft SHA256 (`$imVersion`/`$imSha256` in `build.ps1`, Prüfsumme = Feld `digest` des Release-Assets) und entpackt mit Windows-`tar`. Wird per csproj (`LinkBase="ImageMagick"`) neben die exe kopiert; die exe sucht es unter `<exe-Ordner>\ImageMagick\magick.exe`.
- `HEIC2JPG_loc.ps1` – Kommandozeilen-Variante (wandelt einen Ordner um, schreibt ein Log); nutzt `ImageMagick\magick.exe` neben dem Skript, nur ersatzweise `magick` aus dem PATH. Wird ins Paket kopiert. Gleiche ImageMagick-Regeln wie `Converter.cs` (s. u.) – Änderungen in beiden nachziehen.
- `installer\HS-HEIC2JPG.iss` – Inno-Setup-6-Skript. Installiert ohne Adminrechte nach `{autopf}\HubeSoft\HS-HEIC2JPG` (pro Benutzer `%LOCALAPPDATA%\Programs\…`; „für alle Benutzer“ wählbar), Assistent in Englisch, Deutsch, Spanisch, Französisch (Auswahl beim Start; eigene Texte unter `[CustomMessages]`), MIT-Lizenzseite, Startmenü, optional Desktop. Version/Quellordner kommen per `/D` von `build.ps1`. Die `AppId`-GUID nie ändern (sonst keine Updates/Deinstallation über alte Versionen).
- `tools\New-AppIcon.ps1` – erzeugt `src\HEIC2JPG\app.ico` per System.Drawing (nur bei Änderung des Symbols ausführen).

## Bauen und Versionieren

```powershell
.\build.ps1      # → dist\HS-HEIC2JPG\, dist\HS-HEIC2JPG.zip und dist\HS-HEIC2JPG_Setup.exe
dotnet build src\HEIC2JPG\HEIC2JPG.csproj   # nur kompilieren (Debug, bin\Debug)
```

- Programmname (`<AssemblyName>` = HS-HEIC2JPG → Name der exe) und Version (`<Version>`) werden **nur** in `src\HEIC2JPG\HEIC2JPG.csproj` gepflegt (Projektordner/-datei heißen weiterhin HEIC2JPG); `AppInfo.Name` muss zum AssemblyName passen (Einstellungsordner, Texte). Daraus entstehen Dateieigenschaften, „Über“-Dialog und Setup-Version. Hersteller/Copyright/Lizenz stehen ebenfalls dort (`Company`, `Copyright`, `AssemblyMetadata License=MIT`).
- `build.ps1` bricht ab, wenn eine der vier ReadMe-Dateien die Version nicht in der Kopfzeile (`HS-HEIC2JPG x.y.z`) **und** in der Versionsliste nennt, und prüft die Texte mit `tools\Pruefe-Sprachen.ps1`.
- Screenshots: `tools\Screenshot.ps1 -Sprache de|en|es|fr -Darstellung Hell|Dunkel` → `docs\screenshot-<sprache>-<darstellung>.png` (für READMEs und hubesoft.de).
- Das Setup braucht Inno Setup 6 (`winget install JRSoftware.InnoSetup --scope user`, liegt dann unter `%LOCALAPPDATA%\Programs\Inno Setup 6\ISCC.exe`); fehlt es, bricht `build.ps1` ab. WiX wurde wegen der OSMF-Gebühr ab v6 bewusst nicht genommen.
- Installer testen ohne Spuren: `Setup.exe /VERYSILENT /CURRENTUSER /DIR=<Testordner>`, danach `<Testordner>\unins000.exe /VERYSILENT`.
- Die Versionsnummer steht weder im Fenstertitel noch in den Dateinamen in `dist\` (ein neuer Build ersetzt den alten), sondern nur im „Über“-Dialog, in den Dateieigenschaften von exe und Setup sowie in der Windows-App-Liste.
- Für .NET Framework zieht das SDK beim ersten Restore das NuGet-Paket `Microsoft.NETFramework.ReferenceAssemblies` (Internet nötig).

## Wichtige Konventionen und Fallstricke

- **ImageMagick-Aufruf:** `"<quelle>[0]" -auto-orient -quality N "jpg:<ziel>.part"`, danach Umbenennen in `<ziel>`.
  - `[0]` = nur das Hauptbild; manche HEICs enthalten mehrere Bilder, sonst entstehen `-0`/`-1`-Dateien.
  - EXIF/XMP/ICC übernimmt ImageMagick automatisch; `-auto-orient` dreht die Pixel und setzt EXIF-Orientation auf 1 (kein doppeltes Drehen).
  - Erst `.part`, dann umbenennen: abgebrochene Läufe hinterlassen keine halben JPGs, die später fälschlich übersprungen würden.
  - stderr von `magick.exe` ist **UTF-8** (`StandardErrorEncoding = UTF8`), sonst kaputte Umlaute in Pfaden der Fehlermeldungen.
- **JPG-Qualität** wird als Stufe gewählt (`QualityLevels` in `MainForm.cs`: Niedrig 60 / Mittel 75 / Hoch 85 / Sehr hoch 92 = Standard). Die Größenangaben in den Hinweistexten und in `ReadMe.txt` sind an einem 12-MP-iPhone-Foto gemessen (relativ zu 92); bei geänderten Werten beides anpassen. Über 92 wächst die Datei stark ohne sichtbaren Gewinn (95: +40 %, 100: ×2,9).
- **Zeitstempel:** JPG übernimmt `CreationTime` und `LastWriteTime` des Originals. **Idempotenz:** vorhandene JPGs werden standardmäßig übersprungen.
- **Darstellung (System/Hell/Dunkel):** WinForms unter .NET Framework hat keinen Dark Mode – alle Farben setzt `MainForm.ApplyTheme()` aus der `Palette`. Statusfarben hängen an `Entry.Kind` (`StatusKind`) und werden beim Wechsel neu gesetzt; neue Steuerelemente dort ergänzen. Die ListView ist komplett selbst gezeichnet (`OwnerDraw`: Kopf, Zebrastreifen, Auswahl mit Akzentbalken, Status mit Farbpunkt; Zeilenhöhe über eine leere `SmallImageList`, keine Gitterlinien); die letzte Spalte füllt die Restbreite (sonst bleibt rechts ein heller Kopfbereich). Im Modus System reagiert das Fenster auf `SystemEvents.UserPreferenceChanged` (statisches Ereignis → in `Dispose` abmelden). Darstellung und „Über …“ liegen in der Menüzeile (`MenuStrip`, Häkchen werden im `ThemedMenuRenderer` selbst gezeichnet). Fenster-Designs per `SetWindowTheme` erst im `HandleCreated` des jeweiligen Steuerelements setzen (die Kind-Handles entstehen nach dem Hauptfenster). Bekannte Grenzen: MessageBoxen und Dateidialoge bleiben hell.
- **Barrierefreiheit:** Textfarben erfüllen WCAG 2.1 AA (≥ 4,5:1); die Werte stehen als Kommentar in `Theme.cs` – neue Farben nachrechnen. Aktives Windows-Kontrastdesign (`SystemInformation.HighContrast`) hat Vorrang: nur Systemfarben, Menü „Darstellung“ gesperrt. Schrift = Windows-Systemschrift (folgt „Textgröße“), mindestens 10 pt; Größen in Pixeln immer über `S()` (skaliert mit Schrift und DPI), nie fest. Jedes Bedienelement hat ein eindeutiges Tastenkürzel (`&` im Text) und eine Tab-Reihenfolge (Ende von `BuildUi`); Elemente ohne sprechenden Text (z. B. „…“) brauchen `AccessibleName`. Texte mit `&`, die kein Kürzel sind, mit `UseMnemonic = false`.
- Während einer Umwandlung (`cts != null`) sind Liste, Drag & Drop und Optionen gesperrt; Schließen des Fensters bricht erst ab (`closeWhenDone`) und schließt dann.
- **Dateikodierung:** `.ps1`-Dateien als UTF-8 **mit BOM** speichern (Windows PowerShell 5.1 zerstört sonst Umlaute); `ReadMe.txt`/`LICENSE.txt` mit CRLF.
- **Testen ohne Klicken:** exe mit Ordner als Argument starten (lädt die Fotos vor). WinForms-Knöpfe erscheinen in UI Automation als „Pane“ ohne InvokePattern → Klick per `PostMessage(hwnd, BM_CLICK=0xF5)`. EXIF prüfen mit `ImageMagick\magick.exe identify -format '%[EXIF:*]' <datei>`. `Converter` lässt sich per Reflection aus der gebauten exe aufrufen.
- **Mehrsprachigkeit (de, en, es, fr):** keine festen Texte im Code – Schlüssel in **allen vier** `Texte*.resx`, Zugriff mit `T("…")`/`F("…")`. Beschriftungen setzt `MainForm.ApplyTexts()` (auch nach einem Sprachwechsel); neue Steuerelemente dort ergänzen. Status in Liste und Statuszeile als `Func<string>` speichern, damit er dem Sprachwechsel folgt. Tastenkürzel je Sprache eindeutig halten. `/lang:xx` überschreibt die gespeicherte Wahl für einen Start. Während einer Umwandlung ist das Sprachmenü gesperrt. Zahlen über `Sprache.Kultur`.
- **GitHub-Texte:** `README.md` (Englisch) sowie `README.de.md`, `README.es.md`, `README.fr.md` gemeinsam pflegen; hubesoft.de liest sie (Überschrift „Features“/„Funktionen“/„Funciones“/„Fonctions“).
- Bezeichner und Kommentare sind deutsch – im selben Stil weiterführen.
