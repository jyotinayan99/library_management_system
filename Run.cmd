@echo off
cd /d "%~dp0"
dotnet run --project src/Desktop
if errorlevel 1 pause
