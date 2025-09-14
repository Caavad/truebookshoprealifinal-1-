# Настройка SQL Server для BookShop Backend

## Требования
- Microsoft SQL Server (любая версия: Express, Standard, Enterprise)
- SQL Server Management Studio (SSMS) - для управления базой данных

## Шаг 1: Проверка SQL Server
1. Откройте **Службы** (Services) в Windows
2. Найдите и убедитесь, что запущены:
   - **SQL Server (MSSQLSERVER)** или **SQL Server (SQLEXPRESS)**
   - **SQL Server Browser**

## Шаг 2: Определение имени сервера
### Вариант 1: Локальный экземпляр по умолчанию
```
Server=localhost
```

### Вариант 2: Express версия
```
Server=localhost\SQLEXPRESS
```

### Вариант 3: Именованный экземпляр
```
Server=localhost\INSTANCENAME
```

### Вариант 4: Удаленный сервер
```
Server=YOUR_SERVER_IP\INSTANCENAME
```

## Шаг 3: Настройка аутентификации

### Windows Authentication (рекомендуется для разработки)
```json
"DefaultConnection": "Server=localhost;Database=BookShopDb;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
```

### SQL Server Authentication
```json
"DefaultConnection": "Server=localhost;Database=BookShopDb;User Id=YourUsername;Password=YourPassword;MultipleActiveResultSets=true;TrustServerCertificate=true"
```

## Шаг 4: Создание базы данных
1. Откройте SQL Server Management Studio
2. Подключитесь к серверу
3. Создайте новую базу данных `BookShopDb`
4. Или оставьте пустой - EF Core создаст её автоматически

## Шаг 5: Проверка подключения
1. Запустите проект: `dotnet run`
2. Проверьте логи - должна появиться информация о создании базы данных
3. Откройте Swagger UI: `http://localhost:5000` или `https://localhost:5001`

## Возможные проблемы и решения

### Ошибка: "Cannot connect to server"
- Проверьте, что SQL Server запущен
- Проверьте правильность имени сервера
- Убедитесь, что порт 1433 открыт

### Ошибка: "Login failed"
- Проверьте настройки аутентификации
- Убедитесь, что пользователь имеет права на создание базы данных

### Ошибка: "TrustServerCertificate"
- Добавьте `TrustServerCertificate=true` в строку подключения
- Или настройте SSL сертификат в SQL Server

## Полезные команды PowerShell
```powershell
# Проверка служб SQL Server
Get-Service | Where-Object {$_.Name -like "*SQL*"}

# Запуск SQL Server Browser
Start-Service "SQL Server Browser"

# Проверка портов
netstat -an | findstr 1433
```

## Следующие шаги
После успешного подключения:
1. Запустите миграции: `dotnet ef database update`
2. Проверьте API endpoints через Swagger
3. Добавьте тестовые данные через API
