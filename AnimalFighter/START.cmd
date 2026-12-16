@echo off
setlocal
cd /d "%~dp0" || exit /b 1
if not exist "Play\BattleArenaServer.exe" (
  echo For a source checkout, use run-local.cmd. For the submission, extract the entire ZIP first.
  pause
  exit /b 1
)
set "client=TestClient.exe"
if exist "Play\AnimalFighter.exe" set "client=AnimalFighter.exe"
if not exist "Play\%client%" (
  echo Client not found. Extract the entire ZIP.
  pause
  exit /b 1
)
powershell.exe -NoProfile -NonInteractive -Command "$p=[Net.NetworkInformation.IPGlobalProperties]::GetIPGlobalProperties(); if (($p.GetActiveTcpListeners().Port -contains 7777) -or ($p.GetActiveUdpListeners().Port -contains 7778)) {exit 1}"
if errorlevel 1 (
  echo Cannot start. Close the previous server and check TCP 7777 and UDP 7778.
  pause
  exit /b 1
)
start "Animal Fighter Server" "Play\BattleArenaServer.exe"
powershell.exe -NoProfile -NonInteractive -Command "$p=[Net.NetworkInformation.IPGlobalProperties]::GetIPGlobalProperties(); for($i=0;$i -lt 150;$i++){ if (($p.GetActiveTcpListeners().Port -contains 7777) -and ($p.GetActiveUdpListeners().Port -contains 7778)) {exit 0}; Start-Sleep -Milliseconds 100 }; exit 1"
if errorlevel 1 (
  echo Check the server window. Once ready, open Play\%client% twice.
  pause
  exit /b 1
)
start "Player 1" "Play\%client%" --seat 1
start "Player 2" "Play\%client%" --seat 2
