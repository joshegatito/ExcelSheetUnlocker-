@echo off
set MSBUILD=C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\MSBuild\Current\Bin\MSBuild.exe

"%MSBUILD%" ExcelUnlocker.csproj -p:Configuration=Release -nologo
if errorlevel 1 (
    echo.
    echo [FAIL] Compilacion fallida.
) else (
    echo.
    echo [OK] bin\Release\ExcelUnlocker.exe
)
pause
