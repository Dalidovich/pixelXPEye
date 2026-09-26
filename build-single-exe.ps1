[CmdletBinding()]
param(
    [string]$ProjectDir = (Join-Path $PSScriptRoot 'src\pixelXPEye'),
    [string]$OutputDir = "",
    [string]$Runtime = 'win-x64',
    [string]$Configuration = 'Release',
    [switch]$Launch
)

$ErrorActionPreference = 'Stop'

function Write-Step([string]$msg) {
    Write-Host "`n=== $msg ===" -ForegroundColor Cyan
}

function Assert-SafeOutputDir([string]$path) {
    if (-not $path) { throw 'OutputDir is required, for example: -OutputDir "D:\dist\pixelXPEye"' }
    $full = [System.IO.Path]::GetFullPath($path)
    $protected = @(
        [System.IO.Path]::GetPathRoot($full)
        $env:USERPROFILE
        $env:SystemRoot
        $env:ProgramFiles
        ${env:ProgramFiles(x86)}
        $ProjectDir
        $PSScriptRoot
    ) | Where-Object { $_ }

    foreach ($candidate in $protected) {
        if ($full.TrimEnd('\') -ieq [System.IO.Path]::GetFullPath($candidate).TrimEnd('\')) {
            throw "Refusing to use -OutputDir '$full': the script wipes that directory before copying. Pick a dedicated folder."
        }
    }
    return $full
}

$ExeName = 'pixelXPEye.exe'
$CsprojPath = Join-Path $ProjectDir 'pixelXPEye.csproj'
$PublishDir = Join-Path $ProjectDir "bin\$Configuration\net9.0\$Runtime\publish"

if (-not (Test-Path $CsprojPath)) {
    throw "Project not found: $CsprojPath"
}
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'dotnet SDK not found in PATH'
}

$OutputDir = Assert-SafeOutputDir $OutputDir

Write-Step 'Publishing single-file exe'
if (Test-Path $PublishDir) { Remove-Item $PublishDir -Recurse -Force }
& dotnet publish $CsprojPath `
    -c $Configuration -r $Runtime --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=false `
    -p:IncludeAllContentForSelfExtract=false `
    -p:EnableCompressionInSingleFile=true `
    -p:DebugType=None -p:DebugSymbols=false `
    -p:NoWarn=MSB3246
if ($LASTEXITCODE -ne 0) { throw 'dotnet publish failed' }

Write-Step 'Verifying publish output'
$published = @(Get-ChildItem $PublishDir -Recurse -Force)
$unexpected = @($published | Where-Object { $_.Name -ne $ExeName })
if ($unexpected.Count -gt 0 -or $published.Count -ne 1) {
    $names = ($published | ForEach-Object { $_.FullName.Substring($PublishDir.Length + 1) }) -join ', '
    throw "Publish output must contain only $ExeName, found: $names"
}
Write-Host "OK: $ExeName ($([math]::Round($published[0].Length / 1MB, 1)) MB)" -ForegroundColor Green

Write-Step "Copying to $OutputDir"
Get-Process -Name 'pixelXPEye' -ErrorAction SilentlyContinue |
    Where-Object { $_.Path -like "$OutputDir*" } |
    Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Milliseconds 500
if (Test-Path $OutputDir) { Remove-Item $OutputDir -Recurse -Force }
New-Item -ItemType Directory -Path $OutputDir | Out-Null
Copy-Item (Join-Path $PublishDir '*') $OutputDir -Recurse -Force

Write-Host "`nDone. Artifacts in: $OutputDir" -ForegroundColor Green
Write-Host 'The first launch unpacks runtime\ and settings.json and exits; the next launch opens the window.' -ForegroundColor Green

if ($Launch) {
    Start-Process -FilePath (Join-Path $OutputDir $ExeName) -WorkingDirectory $OutputDir
}
