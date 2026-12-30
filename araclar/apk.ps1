# MyG Drive Assistant Android APK üretir.
# Kullanım: powershell -ExecutionPolicy Bypass -File araclar/apk.ps1
# Anahtar ya da parola repoya yazılmaz; imzalama yerel varsayılan debug anahtarıyla yapılır.

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root 'src/MyG.DriveAssistant.Mobile/MyG.DriveAssistant.Mobile.csproj'
$tfm = 'net11.0-android'
$outDir = Join-Path $root 'yayin'

dotnet publish $project -c Release -f $tfm -nologo -v q
if ($LASTEXITCODE -ne 0) { throw "dotnet publish başarısız (kod $LASTEXITCODE)." }

$binDir = Join-Path $root "src/MyG.DriveAssistant.Mobile/bin/Release/$tfm"
$apk = Get-ChildItem -Path $binDir -Recurse -Filter '*-Signed.apk' | Sort-Object LastWriteTime | Select-Object -Last 1
if (-not $apk) {
    $apk = Get-ChildItem -Path $binDir -Recurse -Filter '*.apk' | Sort-Object LastWriteTime | Select-Object -Last 1
}
if (-not $apk) { throw "APK bulunamadı: $binDir" }

New-Item -ItemType Directory -Force -Path $outDir | Out-Null
$target = Join-Path $outDir 'MyG.DriveAssistant.apk'
Copy-Item -Path $apk.FullName -Destination $target -Force
Write-Output "APK: $target"
