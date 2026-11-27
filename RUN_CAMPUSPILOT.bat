@echo off
setlocal
cd /d "%~dp0CampusPilot.Web"
echo Starting CampusPilot on http://localhost:5176/
echo Requires .NET 10 SDK and restored NuGet packages.
echo Open http://localhost:5176/ in your browser after the server starts.
dotnet run --launch-profile http
if errorlevel 1 (
  echo.
  echo Build or startup failed. Check the error above.
  echo For detailed setup, read START_HERE_Visual_Studio_2026.md.
)
pause
