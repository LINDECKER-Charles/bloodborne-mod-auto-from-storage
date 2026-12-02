@echo off
rem Builds the mod from your own game files and installs it into <game>-mods for shadPS4.
rem Double-click: finds Bloodborne among shadPS4's game folders by itself.
rem Not found? Drop the game folder shadPS4 runs (the one holding eboot.bin) on this file, or set "shadps4GameDir" in local.settings.json.
setlocal
if "%~1"=="" goto :configured
"%~dp0bb-auto-refill.exe" install shadps4 --dir "%~1"
goto :done
:configured
"%~dp0bb-auto-refill.exe" install shadps4
:done
echo.
pause
