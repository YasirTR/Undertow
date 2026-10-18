param(
    [string]$UnityEditorPath = 'C:\Program Files\Unity\Hub\Editor\6000.3.9f1\Editor\Unity.exe'
)
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
if (-not (Test-Path (Join-Path $repo 'ProjectSettings/ProjectVersion.txt'))) { throw 'Run from the Undertow repository.' }
& git -C $repo lfs version
if ($LASTEXITCODE -ne 0) { throw 'Install Git LFS before configuring this clone.' }
& git -C $repo lfs install --local
if ($LASTEXITCODE -ne 0) { throw 'LFS setup failed. Inspect existing hooks; do not overwrite them.' }
$mergeTool = Join-Path (Split-Path $UnityEditorPath -Parent) 'Data/Tools/UnityYAMLMerge.exe'
if (-not (Test-Path -LiteralPath $mergeTool)) { throw "UnityYAMLMerge not found: $mergeTool. Pass -UnityEditorPath for your installation." }
$normalized = $mergeTool.Replace('\', '/')
$driver = '"' + $normalized + '" merge -p %O %B %A %A'
$existing = & git -C $repo config --local --get merge.unityyamlmerge.driver
if ($existing -and $existing -ne $driver) { throw 'A different local Unity merge driver exists; review it manually.' }
& git -C $repo config --local merge.unityyamlmerge.name 'Unity Smart Merge'
if ($LASTEXITCODE -ne 0) { throw 'Cannot configure merge driver name.' }
& git -C $repo config --local merge.unityyamlmerge.driver $driver
if ($LASTEXITCODE -ne 0) { throw 'Cannot configure merge driver.' }
Write-Output 'Configured local Git LFS and UnityYAMLMerge. Global Git settings unchanged.'
