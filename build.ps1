#Requires -Version 5.1
<#
  Baut HS-HEIC2JPG.exe und erstellt die Weitergabe-Pakete:
    dist\HS-HEIC2JPG\             (exe, ImageMagick, Skript, LICENSE.txt, ReadMe.txt)
    dist\HS-HEIC2JPG.zip          (portable Version)
    dist\HS-HEIC2JPG_Setup.exe    (Installationsprogramm, benötigt Inno Setup 6)
  Die Dateinamen enthalten bewusst keine Versionsnummer; ein neuer Build ersetzt den alten.
  Programmname (<AssemblyName>) und Version (<Version>) werden ausschließlich in
  src\HEIC2JPG\HEIC2JPG.csproj gepflegt.
  Voraussetzung zum Bauen: .NET SDK (zum Ausführen der exe nicht nötig), Internet beim ersten Lauf.
  Der Ordner ImageMagick\ ist nicht im Repository: fehlt er oder hat er eine andere Version,
  lädt das Skript das portable ImageMagick von GitHub und prüft die SHA256-Prüfsumme.
  -OhneSetup überspringt das Installationsprogramm.
#>
param([switch]$OhneSetup)
$ErrorActionPreference = 'Stop'
$root    = $PSScriptRoot
$projekt = Join-Path $root 'src\HEIC2JPG\HEIC2JPG.csproj'

$gruppen = ([xml](Get-Content -LiteralPath $projekt -Raw -Encoding UTF8)).Project.PropertyGroup
$version = $gruppen.Version      | Where-Object { $_ } | Select-Object -First 1
$prog    = $gruppen.AssemblyName | Where-Object { $_ } | Select-Object -First 1
if (-not $version -or -not $prog) { throw "<Version> oder <AssemblyName> fehlt in $projekt." }

# Alle vier ReadMe-Dateien müssen zur Version passen (Kopfzeile und Versionsliste)
$v = [regex]::Escape($version)
foreach ($datei in 'ReadMe.txt', 'ReadMe.de.txt', 'ReadMe.es.txt', 'ReadMe.fr.txt') {
    $readme = Get-Content -LiteralPath (Join-Path $root $datei) -Raw -Encoding UTF8
    if ($readme -notmatch "(?m)^$([regex]::Escape($prog)) $v\s*$" -or $readme -notmatch "(?m)^$v\s") {
        throw "$datei nennt '$prog $version' nicht in Kopfzeile und Versionsliste – bitte nachtragen."
    }
}

# Texte: alle Schlüssel in allen vier Sprachen, gleiche Platzhalter
& (Join-Path $root 'tools\Pruefe-Sprachen.ps1')

# Portables ImageMagick (nicht im Git-Repository) bei Bedarf herunterladen und prüfen.
# Neue Version: Name und SHA256 aus dem GitHub-Release übernehmen (Feld "digest" des Assets).
$imVersion = '7.1.2-36'
$imSha256  = '1d8f948f7ed789a74f69bf3dedc60c3935bbef69f283406cee01d35868c6d971'
$imOrdner  = Join-Path $root 'ImageMagick'
$imExe     = Join-Path $imOrdner 'magick.exe'
$imAktuell = (Test-Path -LiteralPath $imExe) -and ((& $imExe -version | Select-Object -First 1) -match [regex]::Escape($imVersion))
if (-not $imAktuell) {
    $imName = "ImageMagick-$imVersion-portable-Q16-x64.7z"
    $tmp    = Join-Path ([IO.Path]::GetTempPath()) ("im_" + [guid]::NewGuid().ToString('N'))
    New-Item -ItemType Directory -Path $tmp | Out-Null
    try {
        Write-Host "Lade ImageMagick $imVersion …"
        $archiv = Join-Path $tmp $imName
        [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
        $alt = $ProgressPreference; $ProgressPreference = 'SilentlyContinue'   # sonst sehr langsam in PS 5.1
        Invoke-WebRequest -UseBasicParsing -Uri "https://github.com/ImageMagick/ImageMagick/releases/download/$imVersion/$imName" -OutFile $archiv
        $ProgressPreference = $alt
        $hash = (Get-FileHash -LiteralPath $archiv -Algorithm SHA256).Hash.ToLowerInvariant()
        if ($hash -ne $imSha256) { throw "Prüfsumme von $imName stimmt nicht (erwartet $imSha256, erhalten $hash)." }
        $entpackt = Join-Path $tmp 'x'
        New-Item -ItemType Directory -Path $entpackt | Out-Null
        & "$env:SystemRoot\System32\tar.exe" -xf $archiv -C $entpackt   # Windows-tar kann 7z
        if ($LASTEXITCODE -ne 0) { throw "Entpacken von $imName fehlgeschlagen." }
        # Die übrigen .exe sind identische 31-MB-Kopien von magick.exe → weglassen
        Get-ChildItem -LiteralPath $entpackt -Filter *.exe | Where-Object Name -ne 'magick.exe' | Remove-Item -Force
        if (Test-Path -LiteralPath $imOrdner) { Remove-Item -LiteralPath $imOrdner -Recurse -Force }
        Move-Item -LiteralPath $entpackt -Destination $imOrdner
    } finally { Remove-Item -LiteralPath $tmp -Recurse -Force -ErrorAction SilentlyContinue }
}

$dist  = Join-Path $root 'dist'
$paket = Join-Path $dist $prog
if (Test-Path -LiteralPath $paket) { Remove-Item -LiteralPath $paket -Recurse -Force }

Write-Host "Baue $prog $version …"
& dotnet build $projekt -c Release -o $paket --nologo -v minimal
if ($LASTEXITCODE -ne 0) { throw "dotnet build fehlgeschlagen (Exitcode $LASTEXITCODE)." }

# Nur weitergeben, was zum Ausführen nötig ist
Get-ChildItem -LiteralPath $paket -File |
    Where-Object { $_.Extension -in '.pdb', '.config' -and $_.Name -ne "$prog.exe.config" } |
    Remove-Item -Force

$zip = "$paket.zip"
if (Test-Path -LiteralPath $zip) { Remove-Item -LiteralPath $zip -Force }
Compress-Archive -Path $paket -DestinationPath $zip

if ($OhneSetup) { Write-Host "Fertig: $paket`n        $zip"; return }

# Installationsprogramm mit Inno Setup 6 (https://jrsoftware.org/isinfo.php)
$iscc = @("$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe",
          "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
          "$env:ProgramFiles\Inno Setup 6\ISCC.exe") |
        Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
if (-not $iscc) { throw 'Inno Setup 6 nicht gefunden (ISCC.exe). Installieren: winget install JRSoftware.InnoSetup --scope user' }

$setup = Join-Path $dist "${prog}_Setup.exe"
if (Test-Path -LiteralPath $setup) { Remove-Item -LiteralPath $setup -Force }
Write-Host "Erstelle Installationsprogramm …"
& $iscc /Q "/DAppVersion=$version" "/DSourceDir=$paket" "/DOutputDir=$dist" (Join-Path $root 'installer\HS-HEIC2JPG.iss')
if ($LASTEXITCODE -ne 0) { throw "Inno Setup fehlgeschlagen (Exitcode $LASTEXITCODE)." }

Write-Host "Fertig: $paket"
Write-Host "        $zip"
Write-Host "        $setup"
