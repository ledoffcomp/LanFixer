@echo off
chcp 65001 >nul
title Сборка LanFixer.exe
cd /d "%~dp0"

if not exist "LanFixer.cs" (
    echo [ОШИБКА] Файл LanFixer.cs не найден в этой папке!
    if "%~1" neq "--no-pause" pause
    exit /b 1
)

echo Компиляция LanFixer.exe (WPF)...

powershell -NoProfile -ExecutionPolicy Bypass -Command "$c = [System.IO.File]::ReadAllText('%~f0', [System.Text.Encoding]::UTF8); Invoke-Expression ($c.Substring($c.LastIndexOf('###POWERSHELL###')))"
if errorlevel 1 (
    echo [ОШИБКА] Не удалось собрать EXE.
    if "%~1" neq "--no-pause" pause
    exit /b 1
)

if exist "LanFixer.exe" (
    echo.
    echo ========================================================
    echo  ГОТОВО! Файл LanFixer.exe успешно создан в этой папке!
    echo  Его можно копировать на флешку и запускать на любом ПК.
    echo ========================================================
) else (
    echo [ОШИБКА] Не удалось собрать EXE.
    if "%~1" neq "--no-pause" pause
    exit /b 1
)

if "%~1" neq "--no-pause" pause
exit /b 0

###POWERSHELL###
$rt = [System.Runtime.InteropServices.RuntimeEnvironment]::GetRuntimeDirectory()
$wpf = Join-Path $rt 'WPF'
$csc = Join-Path $rt 'csc.exe'

$cscArgs = @(
    '/nologo',
    '/target:winexe',
    '/optimize+',
    '/codepage:65001',
    '/out:LanFixer.exe',
    ("/r:{0}" -f (Join-Path $wpf 'PresentationFramework.dll')),
    ("/r:{0}" -f (Join-Path $wpf 'PresentationCore.dll')),
    ("/r:{0}" -f (Join-Path $wpf 'WindowsBase.dll')),
    ("/r:{0}" -f (Join-Path $rt 'System.Xaml.dll')),
    ("/r:{0}" -f (Join-Path $rt 'System.Drawing.dll')),
    ("/r:{0}" -f (Join-Path $rt 'System.ServiceProcess.dll')),
    ("/r:{0}" -f (Join-Path $rt 'System.Management.dll')),
    ("/r:{0}" -f (Join-Path $rt 'System.Core.dll')),
    ("/r:{0}" -f (Join-Path $rt 'Microsoft.CSharp.dll'))
)

if (Test-Path 'icon.ico') {
    $cscArgs += '/win32icon:icon.ico'
}
$cscArgs += 'LanFixer.cs'

& $csc @cscArgs
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
