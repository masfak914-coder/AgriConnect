@echo off
cd /d "%~dp0"
where dotnet >nul 2>&1
if errorlevel 1 (echo Install the .NET 8 SDK first. & pause & exit /b 1)
dotnet --info > Build-Log.txt 2>&1
dotnet build AgriConnect.sln --verbosity minimal >> Build-Log.txt 2>&1
set "BUILD_EXIT=%ERRORLEVEL%"
type Build-Log.txt
echo Build exit code: %BUILD_EXIT%
echo If build failed, send Build-Log.txt for diagnosis.
pause
exit /b %BUILD_EXIT%
