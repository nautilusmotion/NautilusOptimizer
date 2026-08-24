# NauTilus Optimizer - Script de compilacion
# No necesita Visual Studio ni el SDK de .NET: usa el compilador de C# que
# viene incluido en Windows 10 y 11 (.NET Framework 4.x).
#
# Uso:   powershell -ExecutionPolicy Bypass -File build.ps1

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Definition

# Localiza el compilador de C# (csc.exe) del .NET Framework
$fw = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
if (-not (Test-Path (Join-Path $fw 'csc.exe'))) {
    $fw = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319'
}
$csc = Join-Path $fw 'csc.exe'
if (-not (Test-Path $csc)) {
    Write-Host "ERROR: No se encontro csc.exe. Instala .NET Framework 4.x." -ForegroundColor Red
    exit 1
}
$wpf = Join-Path $fw 'WPF'

$dist = Join-Path $root 'dist'
New-Item -ItemType Directory -Force -Path $dist | Out-Null
$out = Join-Path $dist 'NautilusOptimizer.exe'

$refs = @(
    (Join-Path $wpf 'PresentationFramework.dll'),
    (Join-Path $wpf 'PresentationCore.dll'),
    (Join-Path $wpf 'WindowsBase.dll'),
    (Join-Path $fw  'System.Xaml.dll'),
    (Join-Path $fw  'System.dll'),
    (Join-Path $fw  'System.Core.dll'),
    (Join-Path $fw  'System.Xml.dll')
)
$refArgs = $refs | ForEach-Object { "/reference:$_" }

$srcs = Get-ChildItem (Join-Path $root 'src') -Filter *.cs | ForEach-Object { $_.FullName }
$manifest = Join-Path $root 'build\app.manifest'
$icon     = Join-Path $root 'build\appicon.ico'
$iconPng  = Join-Path $root 'build\appicon.png'

Write-Host "Compilando NauTilus Optimizer..." -ForegroundColor Cyan
& $csc /nologo /codepage:65001 /target:winexe /platform:anycpu /optimize+ "/out:$out" "/win32manifest:$manifest" "/win32icon:$icon" "/resource:$iconPng,NautilusOptimizer.appicon.png" $refArgs $srcs

if ($LASTEXITCODE -eq 0 -and (Test-Path $out)) {
    $kb = [int]((Get-Item $out).Length / 1024)
    Write-Host "OK - Compilado: $out ($kb KB)" -ForegroundColor Green
} else {
    Write-Host "La compilacion ha fallado." -ForegroundColor Red
    exit 1
}
