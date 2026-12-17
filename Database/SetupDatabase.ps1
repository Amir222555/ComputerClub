Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$psql = 'C:\Program Files\PostgreSQL\17\bin\psql.exe'
$env:PGCLIENTENCODING = 'UTF8'
Set-Location $PSScriptRoot
& $psql -U postgres -d postgres -v ON_ERROR_STOP=1 -q -c "SET client_min_messages = warning;" -c "DROP DATABASE IF EXISTS computer_club WITH (FORCE);" -c "CREATE DATABASE computer_club ENCODING 'UTF8' TEMPLATE template0;"
if ($LASTEXITCODE -ne 0) { throw 'create database failed' }
foreach ($file in 'CreateTables.sql', 'ReferenceData.sql', 'ImportClients.sql', 'Indexes.sql', 'Objects.sql', 'History.sql', 'Roles.sql') {
    Write-Host "== $file"
    & $psql -U postgres -d computer_club -v ON_ERROR_STOP=1 -P pager=off -q -f $file
    if ($LASTEXITCODE -ne 0) { throw "$file failed" }
}
New-Item -ItemType Directory -Force -Path '..\Export' | Out-Null
& $psql -U postgres -d computer_club -v ON_ERROR_STOP=1 -P pager=off -q -f ExportData.sql
if ($LASTEXITCODE -ne 0) { throw 'export failed' }
Write-Host 'База данных computer_club создана, данные загружены, экспорт выполнен'
