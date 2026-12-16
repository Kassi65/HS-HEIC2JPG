#Requires -Version 5.1
<#
  Wandelt HEIC/HEIF-Fotos lokal in JPG um (Kommandozeilen-Variante von HS-HEIC2JPG).
  Nutzt das mitgelieferte ImageMagick im Unterordner .\ImageMagick neben diesem Skript;
  nur wenn es dort fehlt, wird ein installiertes ImageMagick 7 aus dem PATH verwendet.
  Beispiel: .\HEIC2JPG_loc.ps1 -Source 'D:\Fotos\iPhone' -Recurse

  Parameter:
    -Source     Ordner mit den Fotos (JPGs entstehen daneben)
    -Quality    JPG-Qualität 1-100 (Standard 92; Programmstufen: 60 / 75 / 85 / 92)
    -Recurse    Unterordner einbeziehen
    -Language   Meldungen in de, en, es oder fr (Standard: wie Windows, sonst Englisch)
  Die früheren deutschen Namen (-Quelle, -Qualitaet, -Rekursiv, -Sprache) funktionieren weiterhin.
#>
param(
    [Parameter(Mandatory)][ValidateScript({ Test-Path -LiteralPath $_ -PathType Container })]
    [Alias('Quelle')][string]$Source,
    [ValidateRange(1,100)][Alias('Qualitaet')][int]$Quality = 92,
    [Alias('Rekursiv')][switch]$Recurse,
    [ValidateSet('de', 'en', 'es', 'fr')][Alias('Sprache')][string]$Language
)

# Eigene Variable: $Language ist auf vier Werte geprüft und nähme z. B. "it" nicht an
$lang = if ($Language) { $Language } else { (Get-UICulture).TwoLetterISOLanguageName }
if ($lang -notin 'de', 'en', 'es', 'fr') { $lang = 'en' }
$texte = @{
    de = @{ Fehler = 'FEHLER'; Fertig = 'Fertig: {0} umgewandelt, {1} übersprungen, {2} Fehler. Log: {3}' }
    en = @{ Fehler = 'ERROR';  Fertig = 'Finished: {0} converted, {1} skipped, {2} errors. Log: {3}' }
    es = @{ Fehler = 'ERROR';  Fertig = 'Terminado: {0} convertidas, {1} omitidas, {2} errores. Registro: {3}' }
    fr = @{ Fehler = 'ERREUR'; Fertig = 'Terminé : {0} converties, {1} ignorées, {2} erreurs. Journal : {3}' }
}[$lang]

$magick = Join-Path $PSScriptRoot 'ImageMagick\magick.exe'
if (Test-Path -LiteralPath $magick) {
    $env:MAGICK_HOME = Split-Path -LiteralPath $magick
}
else {
    $magick = (Get-Command magick -ErrorAction Stop).Source   # Abbruch, falls gar kein ImageMagick vorhanden
}
$log = Join-Path $Source ('heic2jpg_{0:yyyyMMdd_HHmmss}.log' -f (Get-Date))

$dateien = Get-ChildItem -LiteralPath $Source -File -Recurse:$Recurse |
           Where-Object { $_.Extension -in '.heic', '.heif' }

$ok = 0; $skip = 0; $err = 0
foreach ($f in $dateien) {
    $ziel = Join-Path $f.DirectoryName ($f.BaseName + '.jpg')
    $tmp  = "$ziel.part"

    # Idempotenz: vorhandene JPGs nicht überschreiben
    if (Test-Path -LiteralPath $ziel) {
        $skip++; "SKIP   $($f.FullName)" | Add-Content -LiteralPath $log -Encoding UTF8; continue
    }

    try {
        # [0]          nur das Hauptbild (HEICs können weitere Bilder enthalten → sonst -0/-1-Dateien)
        # -auto-orient Pixel richtig drehen, EXIF-Orientation wird auf 1 gesetzt
        # EXIF/XMP/ICC übernimmt ImageMagick automatisch.
        # Erst .part schreiben, damit Abbrüche keine halben JPGs hinterlassen.
        $out = & $magick "$($f.FullName)[0]" -auto-orient -quality $Quality "jpg:$tmp" 2>&1
        if ($LASTEXITCODE -ne 0 -or -not (Test-Path -LiteralPath $tmp)) { throw ($out -join ' ') }
        Move-Item -LiteralPath $tmp -Destination $ziel
        $neu = Get-Item -LiteralPath $ziel
        $neu.CreationTime  = $f.CreationTime
        $neu.LastWriteTime = $f.LastWriteTime
        $ok++; "OK     $($f.FullName)" | Add-Content -LiteralPath $log -Encoding UTF8
    }
    catch {
        Remove-Item -LiteralPath $tmp -Force -ErrorAction SilentlyContinue
        $err++; "$($texte.Fehler) $($f.FullName): $_" | Add-Content -LiteralPath $log -Encoding UTF8
    }
}
Write-Host ($texte.Fertig -f $ok, $skip, $err, $log)
