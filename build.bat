@echo off
set MSBUILD=C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\MSBuild\Current\Bin\MSBuild.exe
set CONFUSER=C:\ConfuserEx\Confuser.CLI.exe

"%MSBUILD%" ExcelUnlocker.csproj -p:Configuration=Release -nologo
if errorlevel 1 (
    echo.
    echo [FAIL] Compilacion fallida.
    pause
    exit /b 1
)

echo.
echo [OK] bin\Release\ExcelUnlocker.exe

if not exist "%CONFUSER%" (
    echo.
    echo [SKIP] ConfuserEx no encontrado en %CONFUSER%
    echo        Descargalo de: https://github.com/mkaring/ConfuserEx/releases/latest
    echo        y descomprime en C:\ConfuserEx\
    pause
    exit /b 0
)

echo.
echo [INFO] Ofuscando...
"%CONFUSER%" -n obfuscate.crproj
if errorlevel 1 (
    echo [FAIL] Ofuscacion fallida.
) else (
    echo [OK] bin\Obfuscated\ExcelUnlocker.exe  ^<-- este es el que distribuyes
)

pause
