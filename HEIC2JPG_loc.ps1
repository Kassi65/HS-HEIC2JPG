#Requires -Version 5.1
<#
  Wandelt HEIC/HEIF-Fotos lokal in JPG um (Kommandozeilen-Variante von HS-HEIC2JPG).
  Nutzt das mitgelieferte ImageMagick im Unterordner .\ImageMagick neben diesem Skript;
  nur wenn es dort fehlt, wird ein installiertes ImageMagick 7 aus dem PATH verwendet.
  Beispiel: .\HEIC2JPG_loc.ps1 -Quelle 'D:\Fotos\iPhone' -Rekursiv
#>
param(
    [Parameter(Mandatory)][ValidateScript({ Test-Path -LiteralPath $_ -PathType Container })]
    [string]$Quelle,
    [ValidateRange(1,100)][int]$Qualitaet = 92,
    [switch]$Rekursiv
)

$magick = Join-Path $PSScriptRoot 'ImageMagick\magick.exe'
if (Test-Path -LiteralPath $magick) {
    $env:MAGICK_HOME = Split-Path -LiteralPath $magick
}
else {
    $magick = (Get-Command magick -ErrorAction Stop).Source   # Abbruch, falls gar kein ImageMagick vorhanden
}
$log = Join-Path $Quelle ('heic2jpg_{0:yyyyMMdd_HHmmss}.log' -f (Get-Date))

$dateien = Get-ChildItem -LiteralPath $Quelle -File -Recurse:$Rekursiv |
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
        $out = & $magick "$($f.FullName)[0]" -auto-orient -quality $Qualitaet "jpg:$tmp" 2>&1
        if ($LASTEXITCODE -ne 0 -or -not (Test-Path -LiteralPath $tmp)) { throw ($out -join ' ') }
        Move-Item -LiteralPath $tmp -Destination $ziel
        $neu = Get-Item -LiteralPath $ziel
        $neu.CreationTime  = $f.CreationTime
        $neu.LastWriteTime = $f.LastWriteTime
        $ok++; "OK     $($f.FullName)" | Add-Content -LiteralPath $log -Encoding UTF8
    }
    catch {
        Remove-Item -LiteralPath $tmp -Force -ErrorAction SilentlyContinue
        $err++; "FEHLER $($f.FullName): $_" | Add-Content -LiteralPath $log -Encoding UTF8
    }
}
Write-Host "Fertig: $ok konvertiert, $skip übersprungen, $err Fehler. Log: $log"
