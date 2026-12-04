<#
.SYNOPSIS
  Builds Entities Give Research into 1.6\Assemblies.
.DESCRIPTION
  Uses the .NET 8 SDK (user install at %LOCALAPPDATA%\Microsoft\dotnet-sdk8, else dotnet on PATH).
  -Deploy links this repo into the game's Mods folder as a directory junction (only run it when you mean to).
#>
param(
  [switch]$Deploy,
  [string]$RimWorldDir = 'C:\Program Files (x86)\Steam\steamapps\common\RimWorld'
)
$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent $PSScriptRoot
$dotnet = Join-Path $env:LOCALAPPDATA 'Microsoft\dotnet-sdk8\dotnet.exe'
if (-not (Test-Path $dotnet)) { $dotnet = 'dotnet' }

& $dotnet build (Join-Path $repo 'Source\EntitiesGiveResearch.csproj') -c Release -nologo "-p:RimWorldDir=$RimWorldDir"
if ($LASTEXITCODE -ne 0) { throw "Build failed ($LASTEXITCODE)" }
Get-Item (Join-Path $repo '1.6\Assemblies\EntitiesGiveResearch.dll') | Select-Object FullName, Length, LastWriteTime

if ($Deploy) {
  $link = Join-Path $RimWorldDir 'Mods\EntitiesGiveResearch'
  if (Test-Path $link) { Write-Host "Already present: $link" }
  else { New-Item -ItemType Junction -Path $link -Target $repo | Out-Null; Write-Host "Linked $link -> $repo" }
}
