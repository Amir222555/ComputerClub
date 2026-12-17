Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$script = Join-Path $PSScriptRoot 'Backup.ps1'
$action = New-ScheduledTaskAction -Execute 'powershell.exe' -Argument "-ExecutionPolicy Bypass -File `"$script`""
$trigger = New-ScheduledTaskTrigger -Daily -At '03:00'
Register-ScheduledTask -TaskName 'ComputerClub Backup' -Action $action -Trigger $trigger -Description 'Ежедневно в 03:00: VACUUM ANALYZE и резервная копия базы computer_club' -Force | Out-Null
$task = Get-ScheduledTask -TaskName 'ComputerClub Backup'
$info = $task | Get-ScheduledTaskInfo
Write-Host 'Задание планировщика Windows для автоматического обслуживания БД'
[PSCustomObject]@{
    'Имя задания' = $task.TaskName
    'Состояние' = $task.State
    'Расписание' = 'ежедневно в ' + ([datetime]$task.Triggers[0].StartBoundary).ToString('HH:mm')
    'Следующий запуск' = $info.NextRunTime
    'Команда' = $task.Actions[0].Execute + ' ' + $task.Actions[0].Arguments
    'Описание' = $task.Description
} | Format-List
