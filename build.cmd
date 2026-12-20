@echo off
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /optimize+ /resource:Heroes.png,Heroes.png /out:Basement.exe Basement.cs Yard.cs Combat.cs Animation.cs CombatTests.cs Bath.cs Interface.cs Enemies.cs
if errorlevel 1 exit /b 1
start "" /wait Basement.exe --test
exit /b %errorlevel%
