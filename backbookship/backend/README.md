# BookShop API

## Описание

BookShop API - это RESTful веб-сервис для управления книжным магазином, построенный на .NET 9.0. API предоставляет функциональность для управления книгами, пользователями, заказами и отзывами.

## Основные возможности

- **Управление книгами**: CRUD операции для книг и их форматов
- **Аутентификация и авторизация**: JWT токены, роли пользователей
- **Управление заказами**: Создание и отслеживание заказов
- **Система отзывов**: Оценка и комментирование книг
- **Поиск и фильтрация**: Поиск книг по различным критериям
- **Валидация данных**: FluentValidation для проверки входных данных
- **Логирование**: Структурированное логирование с Serilog
- **Документация API**: Swagger/OpenAPI документация

## Технологии

- **.NET 9.0** - Основная платформа
- **Entity Framework Core** - ORM для работы с базой данных
- **SQL Server** - База данных
- **JWT Bearer** - Аутентификация
- **AutoMapper** - Маппинг объектов
- **FluentValidation** - Валидация данных
- **Serilog** - Логирование
- **Swagger/OpenAPI** - Документация API
- **xUnit** - Unit тестирование

## Архитектура

Проект следует принципам Clean Architecture и использует следующие паттерны:

- **Repository Pattern** - Абстракция доступа к данным
- **Service Layer** - Бизнес-логика
- **DTO Pattern** - Передача данных между слоями
- **Dependency Injection** - Управление зависимостями

## Структура проекта

```
backend/
├── Controllers/          # API контроллеры
├── Data/                # DbContext и конфигурация БД
├── DTOs/                # Data Transfer Objects
├── Mappings/            # AutoMapper профили
├── Models/              # Модели данных
├── Services/            # Бизнес-логика
│   └── Interfaces/      # Интерфейсы сервисов
├── Validators/          # FluentValidation валидаторы
└── Program.cs           # Точка входа приложения
```

## Установка и запуск

### Предварительные требования

- .NET 9.0 SDK
- SQL Server или SQL Server LocalDB
- Visual Studio 2022 или VS Code

### Шаги установки

1. **Клонирование репозитория**
   ```bash
   git clone <repository-url>
   cd backbookship/backend
   ```

2. **Восстановление пакетов**
   ```bash
   dotnet restore
   ```

3. **Настройка базы данных**
   
   Обновите строку подключения в `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=BookShopDb;Trusted_Connection=true;MultipleActiveResultSets=true"
     }
   }
   ```

4. **Запуск приложения**
   ```bash
   dotnet run
   ```

5. **Открытие Swagger UI**
   
   Перейдите по адресу: `https://localhost:7000` (или `http://localhost:5000`)

## API Endpoints

### Аутентификация

- `POST /api/auth/login` - Вход в систему
- `POST /api/auth/register` - Регистрация пользователя
- `POST /api/auth/validate` - Проверка токена

### Книги

- `GET /api/books` - Получить все книги
- `GET /api/books/{id}` - Получить книгу по ID
- `GET /api/books/category/{category}` - Получить книги по категории
- `GET /api/books/search?q={query}` - Поиск книг
- `GET /api/books/categories` - Получить все категории
- `POST /api/books` - Создать книгу (Admin)
- `PUT /api/books/{id}` - Обновить книгу (Admin)
- `DELETE /api/books/{id}` - Удалить книгу (Admin)

### Заказы

- `GET /api/orders` - Получить все заказы (Admin)
- `GET /api/orders/my-orders` - Получить заказы текущего пользователя
- `GET /api/orders/{id}` - Получить заказ по ID
- `POST /api/orders` - Создать заказ
- `PUT /api/orders/{id}/status` - Обновить статус заказа (Admin)
- `DELETE /api/orders/{id}` - Удалить заказ (Admin)

### Отзывы

- `GET /api/reviews/book/{bookId}` - Получить отзывы по книге
- `GET /api/reviews/{id}` - Получить отзыв по ID
- `POST /api/reviews` - Создать отзыв
- `PUT /api/reviews/{id}` - Обновить отзыв
- `DELETE /api/reviews/{id}` - Удалить отзыв

## Аутентификация

API использует JWT токены для аутентификации. Для доступа к защищенным endpoints необходимо:

1. Зарегистрироваться или войти в систему
2. Получить JWT токен
3. Добавить токен в заголовок `Authorization: Bearer {token}`

### Роли пользователей

- **Customer** - Обычный пользователь (по умолчанию)
- **Admin** - Администратор системы

## Модели данных

### Book
- `Id` - Уникальный идентификатор
- `Title` - Название книги
- `Author` - Автор
- `Description` - Описание
- `Category` - Категория
- `Rating` - Рейтинг (0-5)
- `StockCount` - Количество на складе
- `Formats` - Доступные форматы

### BookFormat
- `Id` - Уникальный идентификатор
- `Format` - Тип формата (ebook, audiobook, paperback, hardcover)
- `Language` - Язык
- `Price` - Цена
- `StockCount` - Количество на складе
- `FileSizeMB` - Размер файла (для цифровых форматов)
- `Pages` - Количество страниц (для печатных форматов)

### User
- `Id` - Уникальный идентификатор
- `Email` - Email адрес
- `Username` - Имя пользователя
- `FirstName` - Имя
- `LastName` - Фамилия
- `Role` - Роль пользователя
- `IsActive` - Активен ли пользователь

### Order
- `Id` - Уникальный идентификатор
- `OrderNumber` - Номер заказа
- `UserId` - ID пользователя
- `TotalAmount` - Общая сумма
- `Status` - Статус заказа
- `OrderItems` - Элементы заказа

## Тестирование

### Запуск unit тестов

```bash
dotnet test
```

### Покрытие кода

```bash
dotnet test --collect:"XPlat Code Coverage"
```

## Логирование

Приложение использует Serilog для структурированного логирования. Логи сохраняются в:

- Консоль (в режиме разработки)
- Файлы в папке `logs/` (с ротацией по дням)

## Конфигурация

Основные настройки в `appsettings.json`:

- `ConnectionStrings` - Строки подключения к БД
- `JwtSettings` - Настройки JWT токенов
- `Logging` - Настройки логирования

## Развертывание

### Docker

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["backend.csproj", "."]
RUN dotnet restore
COPY . .
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "backend.dll"]
```

### Azure

1. Создайте App Service в Azure
2. Настройте строку подключения к Azure SQL
3. Обновите JWT настройки для продакшена
4. Разверните приложение

## Безопасность

- Пароли хешируются с помощью BCrypt
- JWT токены имеют ограниченное время жизни
- Валидация всех входных данных
- CORS настроен для фронтенда
- Логирование всех операций

## Мониторинг

- Health checks для проверки состояния приложения
- Структурированное логирование для анализа
- Метрики производительности

## Поддержка

Для получения поддержки обращайтесь к команде разработки:
- Email: support@bookshop.com
- GitHub Issues: [ссылка на репозиторий]

## Лицензия

Этот проект создан в рамках курсовой работы по .NET.
