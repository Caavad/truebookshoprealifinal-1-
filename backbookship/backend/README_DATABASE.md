# 🗄️ Настройка базы данных SQL Server для BookShop

## 📋 Что уже настроено

✅ **Entity Framework Core** - установлен и настроен  
✅ **SQL Server Provider** - пакет `Microsoft.EntityFrameworkCore.SqlServer`  
✅ **DbContext** - `BookShopDbContext` настроен в `Program.cs`  
✅ **Строка подключения** - базовая конфигурация в `appsettings.json`  
✅ **Автоматическое создание БД** - `EnsureCreated()` при запуске  

## 🚀 Быстрый старт

### 1. Проверьте SQL Server
```powershell
# Запустите скрипт проверки
.\check-sql-server.ps1
```

### 2. Запустите проект
```bash
dotnet run
```

### 3. Проверьте логи
Должны появиться сообщения:
- ✅ Successfully connected to database
- ✅ Database schema verified/created

## 🔧 Настройка подключения

### Вариант A: Локальный SQL Server (по умолчанию)
```json
"DefaultConnection": "Server=localhost;Database=BookShopDb;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
```

### Вариант B: SQL Server Express
```json
"DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=BookShopDb;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
```

### Вариант C: SQL Server Authentication
```json
"DefaultConnection": "Server=localhost;Database=BookShopDb;User Id=YourUsername;Password=YourPassword;MultipleActiveResultSets=true;TrustServerCertificate=true"
```

## 📁 Структура базы данных

При запуске автоматически создаются таблицы:
- **Users** - пользователи системы
- **Books** - книги
- **Orders** - заказы
- **OrderItems** - элементы заказов
- **Reviews** - отзывы
- **BookFormats** - форматы книг

## 🧪 Тестирование

### 1. Проверка подключения
```bash
dotnet run
```
Смотрите логи на предмет ошибок подключения.

### 2. Swagger UI
Откройте: `http://localhost:5000` или `https://localhost:5001`

### 3. Тестовые API endpoints
- `GET /api/books` - список книг
- `GET /api/users` - список пользователей

## ❌ Решение проблем

### Ошибка: "Cannot connect to server"
```bash
# 1. Проверьте службы SQL Server
Get-Service | Where-Object {$_.Name -like "*SQL*"}

# 2. Запустите SQL Server Browser
Start-Service "SQL Server Browser"

# 3. Проверьте порт 1433
netstat -an | findstr 1433
```

### Ошибка: "Login failed"
- Проверьте правильность имени пользователя/пароля
- Убедитесь, что пользователь имеет права на создание БД
- Попробуйте Windows Authentication

### Ошибка: "TrustServerCertificate"
Добавьте в строку подключения:
```
TrustServerCertificate=true
```

## 📚 Полезные команды

### Entity Framework
```bash
# Создание миграции
dotnet ef migrations add InitialCreate

# Применение миграций
dotnet ef database update

# Удаление БД
dotnet ef database drop
```

### SQL Server
```sql
-- Проверка подключения
SELECT @@VERSION

-- Список баз данных
SELECT name FROM sys.databases

-- Список таблиц
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES
```

## 🔐 Безопасность

### Для разработки
- `TrustServerCertificate=true` - игнорирует SSL сертификат
- `Trusted_Connection=true` - использует Windows Authentication

### Для продакшена
- `Encrypt=true` - включает шифрование
- `TrustServerCertificate=false` - проверяет SSL сертификат
- Используйте SQL Server Authentication с сильным паролем

## 📞 Поддержка

Если проблемы остаются:
1. Проверьте логи в папке `logs/`
2. Запустите `check-sql-server.ps1`
3. Проверьте настройки брандмауэра Windows
4. Убедитесь, что SQL Server установлен корректно

## 🎯 Следующие шаги

После успешного подключения:
1. Добавьте тестовые данные через API
2. Настройте миграции для управления схемой БД
3. Добавьте индексы для оптимизации
4. Настройте резервное копирование
