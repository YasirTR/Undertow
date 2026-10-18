param([string]$PythonPath = 'python')
$ErrorActionPreference = 'Stop'
& $PythonPath (Join-Path $PSScriptRoot 'check_foundation.py')
if ($LASTEXITCODE -ne 0) { throw 'Foundation checks failed. See results above.' }
