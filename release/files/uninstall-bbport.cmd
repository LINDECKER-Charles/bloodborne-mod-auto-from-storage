@echo off
rem Removes the mod from bbport's mods folder (only the folder this tool created).
rem Drop your bbport folder (the one holding Bloodborne.exe) on this file,
rem or set "bbportDir" in local.settings.json and double-click it.
setlocal
if "%~1"=="" goto :configured
"%~dp0bb-auto-refill.exe" uninstall bbport --dir "%~1"
goto :done
:configured
"%~dp0bb-auto-refill.exe" uninstall bbport
:done
echo.
pause
