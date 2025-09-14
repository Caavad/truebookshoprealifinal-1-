Write-Host "=== Проверка SQL Server ===" -ForegroundColor Green

Write-Host "`n1. Проверка служб SQL Server:" -ForegroundColor Yellow
$sqlServices = Get-Service | Where-Object {$_.Name -like "*SQL*"}
foreach ($service in $sqlServices) {
    $status = if ($service.Status -eq "Running") { "✅ Запущена" } else { "❌ Остановлена" }
    Write-Host "   $($service.Name): $status" -ForegroundColor $(if ($service.Status -eq "Running") { "Green" } else { "Red" })
}


Write-Host "`n2. Проверка порта 1433:" -ForegroundColor Yellow
$port1433 = netstat -an | findstr ":1433"
if ($port1433) {
    Write-Host "   ✅ Порт 1433 активен" -ForegroundColor Green
    Write-Host "   $port1433" -ForegroundColor Gray
} else {
    Write-Host "   ❌ Порт 1433 не активен" -ForegroundColor Red
}


Write-Host "`n3. Тест подключения к SQL Server:" -ForegroundColor Yellow
try {
    $connection = New-Object System.Data.SqlClient.SqlConnection
    $connection.ConnectionString = "Server=localhost;Database=master;Trusted_Connection=true;TrustServerCertificate=true;Connection Timeout=5"
    $connection.Open()
    Write-Host "   ✅ Успешное подключение к SQL Server" -ForegroundColor Green
    $connection.Close()
} catch {
    Write-Host "   ❌ Ошибка подключения: $($_.Exception.Message)" -ForegroundColor Red
}


Write-Host "`n4. Информация о SQL Server:" -ForegroundColor Yellow
try {
    $connection = New-Object System.Data.SqlClient.SqlConnection
    $connection.ConnectionString = "Server=localhost;Database=master;Trusted_Connection=true;TrustServerCertificate=true;Connection Timeout=5"
    $connection.Open()
    
    $command = New-Object System.Data.SqlClient.SqlCommand("SELECT @@VERSION", $connection)
    $version = $command.ExecuteScalar()
    Write-Host "   ✅ Версия SQL Server:" -ForegroundColor Green
    Write-Host "   $version" -ForegroundColor Gray
    
    $connection.Close()
} catch {
    Write-Host "   ❌ Не удалось получить версию SQL Server" -ForegroundColor Red
}

Write-Host "`n=== Проверка завершена ===" -ForegroundColor Green
Write-Host "`nЕсли есть проблемы:" -ForegroundColor Yellow
Write-Host "1. Убедитесь, что SQL Server установлен и запущен" -ForegroundColor White
Write-Host "2. Проверьте настройки брандмауэра Windows" -ForegroundColor White
Write-Host "3. Убедитесь, что SQL Server Browser запущен" -ForegroundColor White
Write-Host "4. Проверьте строку подключения в appsettings.json" -ForegroundColor White
