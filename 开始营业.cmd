@echo off
if not exist "%~dp0Builds\Windows\BobaIslands.exe" (
    cd /d "%~dp0"
    powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Build.ps1" -Run
    if errorlevel 1 pause
    exit /b
)
cd /d "%~dp0Builds\Windows"
start "" "%~dp0Builds\Windows\BobaIslands.exe"
