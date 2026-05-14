@echo off
cd /d "%~dp0..\backend\Arenda.API"
dotnet restore
dotnet run --launch-profile https
pause
