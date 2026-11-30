$ErrorActionPreference = "Stop"

$projectRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$sources = @(
    "AntigravityAccountSwitcher.cs",
    "TrayUi.cs",
    "ManagerUi.cs",
    "TrayPopup.cs",
    "SwitcherAppearance.cs"
) | ForEach-Object { Join-Path $projectRoot $_ }
$manifest = Join-Path $projectRoot "app.manifest"
$outputDirectory = Join-Path $projectRoot "dist"
$output = Join-Path $outputDirectory "AntigravityAccountSwitcher.exe"
$compiler = "$env:SystemRoot\Microsoft.NET\Framework64\v4.0.30319\csc.exe"

if (-not (Test-Path -LiteralPath $compiler)) {
    throw "The Windows C# compiler was not found."
}

New-Item -ItemType Directory -Force -Path $outputDirectory | Out-Null

& $compiler `
    /nologo `
    /target:winexe `
    /platform:x64 `
    /optimize+ `
    /win32manifest:"$manifest" `
    /out:"$output" `
    /reference:System.dll `
    /reference:System.Core.dll `
    /reference:System.Drawing.dll `
    /reference:System.Windows.Forms.dll `
    $sources

if ($LASTEXITCODE -ne 0) {
    throw "Compilation failed with exit code $LASTEXITCODE."
}

Write-Output $output
