@echo off
rem Removes the files this tool placed in <game>-mods (checked by hash).
rem Drop the game folder shadPS4 runs (the one holding eboot.bin) on this file,
rem or set "shadps4GameDir" in local.settings.json and double-click it.
setlocal
if "%~1"=="" goto :configured
"%~dp0bb-auto-refill.exe" uninstall shadps4 --dir "%~1"
goto :done
:configured
"%~dp0bb-auto-refill.exe" uninstall shadps4
:done
echo.
pause
