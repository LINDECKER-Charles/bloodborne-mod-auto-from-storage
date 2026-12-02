@echo off
rem Lists the consumables that can refill from storage, their current flag and whether config\auto-refill-items.json holds them.
rem Reads the game from local.settings.json (gameDir) or from the bbport launcher; drop a game folder on this file to read another one.
setlocal
if "%~1"=="" goto :configured
"%~dp0bb-auto-refill.exe" list --game "%~1"
goto :done
:configured
"%~dp0bb-auto-refill.exe" list
:done
echo.
pause
