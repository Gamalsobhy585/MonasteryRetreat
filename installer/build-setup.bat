@echo off
cd /d "%~dp0"

if exist publish rmdir /s /q publish
dotnet publish ..\MonasteryRetreat.Desktop\MonasteryRetreat.Desktop.csproj -c Release -r win-x86 --self-contained true -o publish
if errorlevel 1 goto fail

set "ISCC=%LOCALAPPDATA%\Programs\Inno Setup 6\ISCC.exe"
if not exist "%ISCC%" set "ISCC=%ProgramFiles(x86)%\Inno Setup 6\ISCC.exe"
if not exist "%ISCC%" set "ISCC=%ProgramFiles%\Inno Setup 6\ISCC.exe"
"%ISCC%" MonasteryRetreat.iss
if errorlevel 1 goto fail

echo.
echo Done: installer\Output\MonasteryRetreatSetup.exe
pause
exit /b 0

:fail
echo.
echo Build failed. Read the error above.
pause
exit /b 1
