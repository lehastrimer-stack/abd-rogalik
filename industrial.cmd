@echo off
cd /d "%~dp0"
if not exist "Build\Windows\abdrogalik.exe" (
  call build.cmd
  if errorlevel 1 exit /b 1
)
start "" "Build\Windows\abdrogalik.exe" --industrial
