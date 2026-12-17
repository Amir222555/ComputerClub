Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$bin = 'C:\Program Files\PostgreSQL\17\bin'
$folder = Join-Path (Split-Path $PSScriptRoot -Parent) 'Backups'
$file = Get-ChildItem $folder -Filter '*.backup' | Sort-Object LastWriteTime -Descending | Select-Object -First 1
if (-not $file) { throw 'Нет резервных копий' }
Write-Host "Восстановление из файла $($file.Name) в базу computer_club_restore"
& "$bin\psql.exe" -U postgres -h localhost -d postgres -q -c "SET client_min_messages = warning;" -c "DROP DATABASE IF EXISTS computer_club_restore WITH (FORCE);" -c "CREATE DATABASE computer_club_restore;"
if ($LASTEXITCODE -ne 0) { throw 'create failed' }
& "$bin\pg_restore.exe" -U postgres -h localhost -d computer_club_restore $file.FullName
if ($LASTEXITCODE -ne 0) { throw 'pg_restore failed' }
$check = "SELECT 'clients' AS t, count(*) FROM clients UNION ALL SELECT 'bookings', count(*) FROM bookings UNION ALL SELECT 'sessions', count(*) FROM sessions UNION ALL SELECT 'payments', count(*) FROM payments"
Write-Host 'Исходная база computer_club:'
& "$bin\psql.exe" -U postgres -h localhost -d computer_club -c $check
Write-Host 'Восстановленная база computer_club_restore:'
& "$bin\psql.exe" -U postgres -h localhost -d computer_club_restore -c $check
