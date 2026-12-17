@echo off
chcp 65001 >nul
set PGCLIENTENCODING=UTF8
cd /d "%~dp0"
mode con: cols=%5 lines=%6
title %1
if /i "%~x2"==".ps1" (powershell -NoProfile -ExecutionPolicy Bypass -File "%~2") else (set "PGPASSWORD=%~4" & "C:\Program Files\PostgreSQL\17\bin\psql.exe" -h localhost -U %3 -d computer_club -P pager=off -f "%~2")
timeout /t 600 >nul
