# Быстрый старт BookShop API

## 🚀 Запуск за 5 минут

### 1. Установка зависимостей
```bash
# Убедитесь, что у вас установлен .NET 9.0 SDK
dotnet --version

# Если не установлен, скачайте с https://dotnet.microsoft.com/download
```

### 2. Клонирование и настройка
```bash
cd backbookship/backend
dotnet restore
```

### 3. Запуск приложения
```bash
dotnet run
```

### 4. Проверка работы
- Откройте браузер: https://localhost:7000
- Вы увидите Swagger UI с документацией API
- API доступно по адресу: https://localhost:7000/api

## 📚 Первые шаги

### Регистрация пользователя
```bash
curl -X POST "https://localhost:7000/api/auth/register" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@bookshop.com",
    "username": "admin",
    "firstName": "Admin",
    "lastName": "User",
    "password": "admin123"
  }'
```

### Вход в систему
```bash
curl -X POST "https://localhost:7000/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@bookshop.com",
    "password": "admin123"
  }'
```

### Получение списка книг
```bash
curl -X GET "https://localhost:7000/api/books"
```

## 🔧 Настройка базы данных

По умолчанию используется SQL Server LocalDB. Если у вас его нет:

### Вариант 1: Установка SQL Server LocalDB
1. Скачайте SQL Server Express LocalDB
2. Установите и перезапустите приложение

### Вариант 2: Использование SQL Server
Обновите строку подключения в `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=BookShopDb;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

### Вариант 3: Использование Docker
```bash
# Запуск SQL Server в Docker
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourStrong@Passw0rd" \
   -p 1433:1433 --name sqlserver \
   -d mcr.microsoft.com/mssql/server:2022-latest

# Обновление строки подключения
"Server=localhost,1433;Database=BookShopDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=true"
```

## 🧪 Тестирование

### Запуск unit тестов
```bash
cd ../backend.tests
dotnet test
```

### Тестирование API через Swagger
1. Откройте https://localhost:7000
2. Нажмите "Authorize" в правом верхнем углу
3. Введите токен, полученный при входе
4. Тестируйте защищенные endpoints

## 📖 Основные endpoints

| Метод | Endpoint | Описание | Авторизация |
|-------|----------|----------|-------------|
| GET | `/api/books` | Список всех книг | Нет |
| GET | `/api/books/{id}` | Книга по ID | Нет |
| POST | `/api/books` | Создать книгу | Admin |
| GET | `/api/orders/my-orders` | Мои заказы | Да |
| POST | `/api/orders` | Создать заказ | Да |
| POST | `/api/reviews` | Создать отзыв | Да |

## 🔐 Роли пользователей

- **Customer** - Обычный пользователь (по умолчанию)
- **Admin** - Администратор (может управлять книгами)

### Создание админа
По умолчанию создается админ с данными:
- Email: `admin@bookshop.com`
- Password: `admin123`

## 🐛 Решение проблем

### Ошибка "Cannot connect to database"
1. Проверьте, что SQL Server запущен
2. Обновите строку подключения
3. Убедитесь, что LocalDB установлен

### Ошибка "JWT SecretKey not configured"
1. Проверьте файл `appsettings.json`
2. Убедитесь, что SecretKey не пустой

### CORS ошибки
1. Проверьте настройки CORS в `Program.cs`
2. Убедитесь, что фронтенд URL добавлен

### Порт занят
```bash
# Измените порт в launchSettings.json
"applicationUrl": "https://localhost:7001"
```

## 📁 Структура проекта

```
backend/
├── Controllers/     # API контроллеры
├── Data/           # База данных
├── DTOs/           # Модели для API
├── Models/         # Модели данных
├── Services/       # Бизнес-логика
├── Validators/     # Валидация
└── Program.cs      # Точка входа
```

## 🎯 Следующие шаги

1. **Интеграция с фронтендом** - Обновите API endpoints в Next.js приложении
2. **Добавление функций** - Расширьте функциональность по необходимости
3. **Развертывание** - Следуйте инструкциям в `DEPLOYMENT.md`
4. **Мониторинг** - Настройте логирование и мониторинг

## 📞 Поддержка

Если возникли проблемы:
1. Проверьте логи в консоли
2. Убедитесь, что все зависимости установлены
3. Проверьте настройки базы данных
4. Обратитесь к документации в `README.md`

---

**Готово!** 🎉 Ваш BookShop API запущен и готов к использованию!
