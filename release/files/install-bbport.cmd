@echo off
rem Builds the mod from your own game files and installs it into bbport's mods folder.
rem Double-click: finds bbport by itself, near the game its launcher plays.
rem Elsewhere? Drop your bbport folder (the one holding Bloodborne.exe) on this file, or set "bbportDir" in local.settings.json.
setlocal
if "%~1"=="" goto :configured
"%~dp0bb-auto-refill.exe" install bbport --dir "%~1"
goto :done
:configured
"%~dp0bb-auto-refill.exe" install bbport
:done
echo.
pause
