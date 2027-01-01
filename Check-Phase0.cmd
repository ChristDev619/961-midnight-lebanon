@echo off
setlocal
cd /d "%~dp0"
where node >nul 2>nul
if errorlevel 1 (
  echo Node.js 18 or newer is needed for this runner. See README.md for the Unity menu alternative.
  pause
  exit /b 1
)
node Tools\phase0.mjs check
set "CHECK_RESULT=%ERRORLEVEL%"
if not "%CHECK_RESULT%"=="0" echo See the first error above. Logs are under Logs\Phase0.
pause
exit /b %CHECK_RESULT%
