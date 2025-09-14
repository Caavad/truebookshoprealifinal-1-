@echo off
echo Starting BookShop Development Environment...

echo Starting Backend API...
start "Backend API" cmd /k "cd /d backbookship\backend && dotnet run"

timeout /t 3 /nobreak >nul

echo Starting Frontend...
start "Frontend" cmd /k "cd /d frondbookshop && npm run dev"

echo.
echo Both services are starting...
echo Backend will be available at: http://localhost:5033
echo Frontend will be available at: http://localhost:3000
echo Swagger UI: http://localhost:5033/swagger
echo.
pause
