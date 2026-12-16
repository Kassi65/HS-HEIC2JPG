HS-HEIC2JPG 1.3.1
=================
HubeSoft – MIT-Lizenz

Wandelt HEIC/HEIF-Fotos (z. B. vom iPhone) in JPG um. Die EXIF-Daten
(Aufnahmedatum, Kamera, Objektiv, GPS usw.) bleiben dabei erhalten.

Installation
------------
Voraussetzung: Windows 10 oder 11 (64 Bit).

Mit Installationsprogramm (empfohlen):
  HS-HEIC2JPG_Setup.exe starten und dem Assistenten folgen.
  Administratorrechte sind nicht nötig. Danach ist HS-HEIC2JPG im
  Startmenü zu finden; entfernen über Windows-Einstellungen > Apps.

Hinweis zu Windows SmartScreen:
  Programm und Installationsprogramm sind nicht digital signiert. Beim
  ersten Start kann Windows daher "Der Computer wurde durch Windows
  geschützt" bzw. "Unbekannter Herausgeber" melden. Starten über
  "Weitere Informationen" > "Trotzdem ausführen".

Ohne Installation (portabel):
  ZIP-Datei entpacken und HS-HEIC2JPG.exe per Doppelklick starten.
  Den Ordner "ImageMagick" nicht löschen oder verschieben – er muss
  neben HS-HEIC2JPG.exe liegen.

Bedienung
---------
1. HEIC-Fotos oder ganze Ordner in das Fenster ziehen (Ordner werden samt
   Unterordnern durchsucht). Alternativ "Fotos hinzufügen …" oder Fotos
   direkt auf HS-HEIC2JPG.exe ziehen.
2. Ausgabe wählen: Standard ist der Ordner des Originals, wahlweise ein
   anderer Ordner.
3. Optional die JPG-Qualität wählen und "vorhandene JPGs überschreiben"
   einstellen:
     Niedrig    kleinste Dateien (ca. 1/3), Verluste bei genauem Hinsehen
     Mittel     gut für E-Mail und Web (ca. 1/2 der Dateigröße)
     Hoch       kaum sichtbarer Unterschied (ca. 2/3 der Dateigröße)
     Sehr hoch  kein sichtbarer Unterschied zum Original (Standard)
   Die Größenangaben beziehen sich auf "Sehr hoch".
4. "In JPG umwandeln" klicken.

Hinweise
--------
- Vorhandene JPGs werden standardmäßig nicht überschrieben, sondern
  übersprungen.
- Hochkant aufgenommene Fotos werden richtig gedreht.
- Das JPG erhält Erstell- und Änderungsdatum des Originals.
- Doppelklick auf eine Zeile öffnet den Ordner im Explorer;
  Entf entfernt markierte Einträge aus der Liste.
- Die Umwandlung lässt sich jederzeit abbrechen; es bleiben keine halb
  geschriebenen Dateien zurück.
- Menü "Sprache": "Wie Windows" (Standard) folgt der Anzeigesprache von
  Windows (Deutsch, Englisch, Spanisch oder Französisch, sonst Englisch).
  Die Umstellung wirkt sofort und wird gespeichert. Der Startparameter
  /lang:de, /lang:en, /lang:es oder /lang:fr gilt nur für diesen Start.
- Menü "Darstellung": "System" (Standard) folgt der Windows-Einstellung für
  den hellen/dunklen App-Modus; alternativ fest "Hell" oder "Dunkel".
  Die Auswahlen werden gespeichert unter
  %APPDATA%\HubeSoft\HS-HEIC2JPG\einstellungen.ini
- Bedienung per Tastatur: Alt zeigt die Tastenkürzel an (z. B. Alt+U zum
  Umwandeln, Alt+D für das Menü Darstellung); Tab wechselt zwischen den
  Feldern.
- Barrierefreiheit: Die Schrift folgt der Windows-Einstellung "Textgröße"
  (mindestens 10 pt), alle Texte erfüllen den Mindestkontrast nach
  WCAG 2.1 AA. Ein Windows-Kontrastdesign wird automatisch übernommen.

Kommandozeile
-------------
Für Fortgeschrittene liegt HEIC2JPG_loc.ps1 bei. Es wandelt einen ganzen
Ordner ohne Oberfläche um und schreibt dort eine Log-Datei:
  .\HEIC2JPG_loc.ps1 -Source 'D:\Fotos\iPhone' -Recurse -Quality 92
Meldungen folgen der Windows-Sprache, mit -Language de|en|es|fr lässt sie
sich wählen. Die früheren deutschen Parameternamen (-Quelle, -Qualitaet,
-Rekursiv, -Sprache) funktionieren weiterhin.
Es nutzt dasselbe mitgelieferte ImageMagick und muss daher ebenfalls neben
dem Ordner "ImageMagick" liegen.

Lizenz
------
HS-HEIC2JPG: MIT-Lizenz, Copyright (c) 2026 HubeSoft (siehe LICENSE.txt).
Enthält ImageMagick 7 (ImageMagick-Lizenz, siehe ImageMagick\LICENSE.txt).

Drittkomponenten
----------------
Mitgeliefert wird unverändert das portable ImageMagick 7.1.2-36 Q16 x64
(ImageMagick\magick.exe) von https://imagemagick.org, bezogen aus
  https://github.com/ImageMagick/ImageMagick/releases/tag/7.1.2-36
magick.exe enthält fest eingebundene Bibliotheken unter eigenen Lizenzen,
u. a. libheif und libde265 (HEIC-Dekodierung), glib, fribidi, libraw und
liblzma unter der GNU LGPL sowie cairo unter der Mozilla Public License.
Vollständige Liste, Versionen und Lizenztexte: ImageMagick\NOTICE.txt.
Der Quellcode dieser Bibliotheken ist in den dort genannten Repositories
unter https://github.com/ImageMagick verfügbar (genaue Stände in
NOTICE.txt). HS-HEIC2JPG ruft magick.exe nur als eigenständiges Programm
auf; die MIT-Lizenz von HS-HEIC2JPG gilt nicht für ImageMagick.

Versionen
---------
1.3.1  Befehlszeilen-Skript: Parameternamen jetzt englisch (die deutschen gelten
       weiter); keine Fehlermeldung mehr bei anderen Windows-Sprachen.
1.3.0  Oberfläche, Installation und Anleitung in Deutsch, Englisch,
       Spanisch und Französisch.
1.2.1  Absturz beim Entfernen markierter Fotos aus der Liste behoben.
1.2.0  Neues Design: farbiger Kopfbereich, Ablagefläche für Fotos,
       übersichtlichere Liste mit Statusfarben, einheitliche Ausrichtung.
1.1.0  Menüzeile mit Darstellung und Über; JPG-Qualität in Stufen;
       verbesserte Barrierefreiheit (Kontrast, Schriftgröße, Tastatur);
       Installationsprogramm; Kommandozeilen-Skript im Paket.
1.0.0  Erste Version.
