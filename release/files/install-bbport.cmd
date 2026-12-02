@echo off
rem Builds the mod from your own game files and installs it into bbport's mods folder.
rem Drop your bbport folder (the one holding Bloodborne.exe) on this file,
rem or set "bbportDir" in local.settings.json and double-click it.
setlocal
if "%~1"=="" goto :configured
"%~dp0bb-auto-refill.exe" install bbport --dir "%~1"
goto :done
:configured
"%~dp0bb-auto-refill.exe" install bbport
:done
echo.
pause
