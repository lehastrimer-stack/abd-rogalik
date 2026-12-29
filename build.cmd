@echo off
cd /d "%~dp0"
if not defined UNITY_EXE set "UNITY_EXE=%ProgramFiles%\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe"
if not exist "%UNITY_EXE%" (
  echo Set UNITY_EXE to the path to Unity.exe
  exit /b 1
)
start "" /wait "%UNITY_EXE%" -batchmode -nographics -quit -projectPath "%CD%" -executeMethod Desktop.Build -logFile "%CD%\unity.log"
if errorlevel 1 exit /b 1
if /i not "%~1"=="--test" exit /b 0
start "" /wait "Build\Windows\abdrogalik.exe" -batchmode -nographics --test -logFile "%CD%\test.log"
exit /b %errorlevel%
