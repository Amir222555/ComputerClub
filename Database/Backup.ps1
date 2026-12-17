Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$bin = 'C:\Program Files\PostgreSQL\17\bin'
$folder = Join-Path (Split-Path $PSScriptRoot -Parent) 'Backups'
New-Item -ItemType Directory -Force -Path $folder | Out-Null
$file = Join-Path $folder ("computer_club {0}.backup" -f (Get-Date -Format 'yyyy-MM-dd HH-mm'))
& "$bin\vacuumdb.exe" -U postgres -h localhost --analyze --dbname computer_club
if ($LASTEXITCODE -ne 0) { throw 'vacuumdb failed' }
& "$bin\pg_dump.exe" -U postgres -h localhost -F c -f $file computer_club
if ($LASTEXITCODE -ne 0) { throw 'pg_dump failed' }
Get-ChildItem $folder -Filter '*.backup' | Sort-Object LastWriteTime -Descending | Select-Object -Skip 7 | Remove-Item
Write-Host ("Резервная копия создана: {0} ({1:N0} КБ)" -f (Split-Path $file -Leaf), ((Get-Item $file).Length / 1KB))
