# Baut die fertige ZIP-Datei zum Weitergeben: Rechtsklick -> "Mit PowerShell ausführen"
# Darin steckt .NET schon mit, die Empfänger müssen nichts installieren.
$ErrorActionPreference = "Stop"

$wurzel = Split-Path $PSScriptRoot
$projekt = Join-Path $wurzel "Fundortzettel\Fundortzettel.csproj"
$version = ([xml](Get-Content $projekt -Encoding UTF8)).Project.PropertyGroup.Version
$ablage = Join-Path ([IO.Path]::GetTempPath()) "Fundortzettel-Ausgabe"
$ordner = Join-Path $ablage "Fundortzettel"
$zip = Join-Path $wurzel "Ausgabe\Fundortzettel-$version-win-x64.zip"

# Reste des letzten Laufs entfernen
if (Test-Path $ablage) { Remove-Item $ablage -Recurse -Force }

dotnet publish $projekt -c Release -r win-x64 --self-contained true -p:RuntimeFrameworkVersion=9.0.23 -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=none -o $ordner --nologo -v q
if ($LASTEXITCODE -ne 0) { throw "Das Erstellen hat nicht geklappt." }

# Ohne diese Dateien bleibt die Karte leer
$fehlend = Get-ChildItem (Join-Path $wurzel "Fundortzettel\Karte") -File | Where-Object { -not (Test-Path (Join-Path $ordner "Karte\$($_.Name)")) }
if ($fehlend) { throw "Im Ordner Karte fehlt: $($fehlend.Name -join ", ")" }

Remove-Item (Join-Path $ordner "*.xml")
Copy-Item (Join-Path $PSScriptRoot "Anleitung.txt") $ordner
New-Item -ItemType Directory -Force (Split-Path $zip) | Out-Null
Compress-Archive $ordner $zip -Force
Remove-Item $ablage -Recurse -Force

"{0} ({1:N0} MB)" -f $zip, ((Get-Item $zip).Length / 1MB)
"SHA-256: " + (Get-FileHash $zip).Hash
