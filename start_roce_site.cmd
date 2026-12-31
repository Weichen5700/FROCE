@echo off
setlocal
pushd "%~dp0"

powershell.exe -NoProfile -ExecutionPolicy Bypass -Command "$client = $null; try { $client = New-Object System.Net.Sockets.TcpClient; $client.Connect('127.0.0.1', 5050); $client.Close(); exit 0 } catch { if ($client) { $client.Close() }; exit 1 }"
if not errorlevel 1 (
    start "" "http://127.0.0.1:5050"
    popd
    exit /b 0
)

where dotnet >nul 2>nul
if errorlevel 1 (
    echo .NET SDK was not found on PATH.
    pause
    popd
    exit /b 1
)

set "OpenBrowser=true"
dotnet run --project "RoceTool.Web\RoceTool.Web.csproj"
set "exitCode=%ERRORLEVEL%"
popd
if not "%exitCode%"=="0" pause
exit /b %exitCode%
