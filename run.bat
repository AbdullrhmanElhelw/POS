@echo off
chcp 65001 >nul
echo Starting General POS on http://localhost:5000 ...
dotnet run --project src\POS.Web --urls http://localhost:5000
pause
