Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
& 'C:\Program Files\PostgreSQL\17\bin\psql.exe' -U postgres -h localhost -d computer_club -f (Join-Path $PSScriptRoot 'SecurityLog.sql')
$log = Get-ChildItem 'C:\Program Files\PostgreSQL\17\data\log' -Filter '*.log' | Sort-Object LastWriteTime -Descending | Select-Object -First 1
Write-Host "Журнал сервера $($log.Name): подключения и ошибки входа"
Get-Content $log.FullName -Encoding Default | Select-String -Pattern 'viewer_sidorov|operator_petrov|admin_ivanova' | Select-String -Pattern 'авториз|ВАЖНО|FATAL|authoriz' | Where-Object { $_.Line -notmatch 'WHERE' } | Select-Object -Last 6 | ForEach-Object { $_.Line }
