#Requires -Version 5.1
<#
  Erzeugt src\HEIC2JPG\app.ico (16–256 px, PNG-komprimiert): stilisiertes Foto mit „JPG“-Plakette.
  Nur nötig, wenn sich das Symbol ändern soll – app.ico liegt fertig im Projekt.
  Zusätzlich entsteht dasselbe Motiv als Projekt-Logo (PNG, 512 px, z. B. für SourceForge).
#>
param(
    [string]$Logo = (Join-Path $PSScriptRoot '..\docs\logo-512.png'),
    [int]$LogoGroesse = 512
)
Add-Type -AssemblyName System.Drawing
$ziel   = Join-Path $PSScriptRoot '..\src\HEIC2JPG\app.ico'
$groessen = 16, 24, 32, 48, 64, 128, 256

function New-RundRechteck([float]$x, [float]$y, [float]$b, [float]$h, [float]$r) {
    $p = New-Object System.Drawing.Drawing2D.GraphicsPath
    $d = 2 * $r
    $p.AddArc($x, $y, $d, $d, 180, 90)
    $p.AddArc($x + $b - $d, $y, $d, $d, 270, 90)
    $p.AddArc($x + $b - $d, $y + $h - $d, $d, $d, 0, 90)
    $p.AddArc($x, $y + $h - $d, $d, $d, 90, 90)
    $p.CloseFigure()
    $p
}

function New-SymbolPng([int]$s) {
    $bmp = New-Object System.Drawing.Bitmap($s, $s)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode     = 'AntiAlias'
    $g.TextRenderingHint = 'AntiAliasGridFit'
    $g.Clear([System.Drawing.Color]::Transparent)

    # Hintergrund: abgerundetes Quadrat mit Verlauf
    $rand = [Math]::Max(1, $s * 0.04)
    $bg = New-RundRechteck $rand $rand ($s - 2 * $rand) ($s - 2 * $rand) ($s * 0.18)
    $verlauf = New-Object System.Drawing.Drawing2D.LinearGradientBrush(
        (New-Object System.Drawing.PointF(0, 0)), (New-Object System.Drawing.PointF($s, $s)),
        [System.Drawing.Color]::FromArgb(38, 166, 214), [System.Drawing.Color]::FromArgb(25, 82, 170))
    $g.FillPath($verlauf, $bg)

    # Sonne
    $sonne = [System.Drawing.Color]::FromArgb(255, 214, 92)
    $g.FillEllipse((New-Object System.Drawing.SolidBrush($sonne)), $s * 0.58, $s * 0.17, $s * 0.2, $s * 0.2)

    # Berge
    $weiss = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(245, 250, 255))
    $berge = [System.Drawing.PointF[]]@(
        [System.Drawing.PointF]::new($s * 0.12, $s * 0.72),
        [System.Drawing.PointF]::new($s * 0.38, $s * 0.36),
        [System.Drawing.PointF]::new($s * 0.55, $s * 0.58),
        [System.Drawing.PointF]::new($s * 0.66, $s * 0.47),
        [System.Drawing.PointF]::new($s * 0.88, $s * 0.72))
    $g.FillPolygon($weiss, $berge)

    # „JPG“-Plakette ab 32 px
    if ($s -ge 32) {
        $ph = $s * 0.26
        $plakette = New-RundRechteck ($s * 0.12) ($s * 0.66) ($s * 0.76) $ph ($ph * 0.3)
        $g.FillPath((New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 122, 48))), $plakette)
        $font = New-Object System.Drawing.Font('Segoe UI', [float]($ph * 0.62), [System.Drawing.FontStyle]::Bold, [System.Drawing.GraphicsUnit]::Pixel)
        $fmt  = New-Object System.Drawing.StringFormat
        $fmt.Alignment = 'Center'; $fmt.LineAlignment = 'Center'
        $g.DrawString('JPG', $font, [System.Drawing.Brushes]::White,
            (New-Object System.Drawing.RectangleF(($s * 0.12), ($s * 0.66), ($s * 0.76), $ph)), $fmt)
    }
    $g.Dispose()

    $ms = New-Object System.IO.MemoryStream
    $bmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png)
    $bmp.Dispose()
    , $ms.ToArray()
}

$pngs = foreach ($s in $groessen) { , (New-SymbolPng $s) }

# ICO-Datei zusammensetzen: Header, Verzeichnis, PNG-Daten
$out = New-Object System.IO.MemoryStream
$w = New-Object System.IO.BinaryWriter($out)
$w.Write([uint16]0); $w.Write([uint16]1); $w.Write([uint16]$groessen.Count)
$offset = 6 + 16 * $groessen.Count
for ($i = 0; $i -lt $groessen.Count; $i++) {
    $s = $groessen[$i]; $daten = $pngs[$i]
    $w.Write([byte]($s % 256)); $w.Write([byte]($s % 256))   # 256 wird als 0 kodiert
    $w.Write([byte]0); $w.Write([byte]0)
    $w.Write([uint16]1); $w.Write([uint16]32)
    $w.Write([uint32]$daten.Length); $w.Write([uint32]$offset)
    $offset += $daten.Length
}
foreach ($daten in $pngs) { $w.Write($daten) }
$w.Flush()
[System.IO.File]::WriteAllBytes([System.IO.Path]::GetFullPath($ziel), $out.ToArray())
Write-Host "Symbol geschrieben: $([System.IO.Path]::GetFullPath($ziel))"

$logoPfad = [System.IO.Path]::GetFullPath($Logo)
[System.IO.File]::WriteAllBytes($logoPfad, (New-SymbolPng $LogoGroesse))
Write-Host "Logo geschrieben: $logoPfad"
