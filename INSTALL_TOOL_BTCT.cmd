@echo off
setlocal
cd /d "%~dp0"
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0scripts\package_bundle.ps1" -Install
if errorlevel 1 (
    echo.
    echo [LOI] Cai dat that bai. Kiem tra lai .NET SDK hoac dong AutoCAD truoc khi cai.
    pause
    exit /b 1
)
echo.
pause
