# PowerShell script to start both backend and frontend
Write-Host "Starting BookShop Development Environment..." -ForegroundColor Green

# Start Backend in new window
Write-Host "Starting Backend API..." -ForegroundColor Yellow
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd 'backbookship/backend'; dotnet run"

# Wait a bit for backend to start
Start-Sleep -Seconds 3

# Start Frontend in new window
Write-Host "Starting Frontend..." -ForegroundColor Yellow
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd 'Skateshop- - Copy - Copy'; npm run dev"

Write-Host "Both services are starting..." -ForegroundColor Green
Write-Host "Backend will be available at: http://localhost:5033" -ForegroundColor Cyan
Write-Host "Frontend will be available at: http://localhost:3000" -ForegroundColor Cyan
Write-Host "Swagger UI: http://localhost:5033/swagger" -ForegroundColor Cyan
