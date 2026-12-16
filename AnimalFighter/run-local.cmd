@echo off
setlocal
cd /d "%~dp0" || exit /b 1
echo Building Animal Fighter - W10...
dotnet build "AnimalFighter.sln" -c Debug --nologo -m:1 --disable-build-servers
if errorlevel 1 goto failed
if /i "%~1"=="--build-only" exit /b 0

powershell.exe -NoProfile -NonInteractive -Command "$ip = [Net.NetworkInformation.IPGlobalProperties]::GetIPGlobalProperties(); if (($ip.GetActiveTcpListeners().Port -contains 7777) -or ($ip.GetActiveUdpListeners().Port -contains 7778)) { Write-Host 'TCP 7777 or UDP 7778 is busy. Close the previous server first.'; exit 1 }"
if errorlevel 1 goto failed
title Animal Fighter - Server
echo Wait for the server to start, then enter a different nickname in each client.
start "Animal Fighter - Player 1" "TestClient\bin\Debug\net8.0\TestClient.exe"
start "Animal Fighter - Player 2" "TestClient\bin\Debug\net8.0\TestClient.exe"
"BattleArenaServer\bin\Debug\net8.0\BattleArenaServer.exe"
exit /b %errorlevel%

:failed
echo Could not start. See the message above.
if /i not "%~1"=="--build-only" pause
exit /b 1
