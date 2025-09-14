# 📊 Управление данными в BookShop

## 🎯 Принципы

✅ **Данные в базе данных, а не в коде**  
✅ **Чистый и поддерживаемый код**  
✅ **Гибкое управление данными**  

## 🚀 Способы добавления данных

### 1. Автоматическое добавление (при запуске)
Данные автоматически добавляются при первом запуске приложения через `DataSeedService`.

### 2. Через API (рекомендуется)
```bash
# Добавить данные через API
POST /api/data/seed
Authorization: Bearer <admin-token>
```

### 3. Через SQL скрипт
```sql
-- Запустите в SQL Server Management Studio
-- Файл: Scripts/seed-data.sql
```

### 4. Через Swagger UI
1. Откройте `http://localhost:5033`
2. Найдите `POST /api/data/seed`
3. Нажмите "Try it out"
4. Нажмите "Execute"

## 📁 Структура данных

### Книги (Books)
- The Pragmatic Programmer
- Clean Code  
- Atomic Habits
- Sapiens: A Brief History of Humankind
- 1984

### Форматы книг (BookFormats)
- Ebook (PDF)
- Paperback (Мягкая обложка)
- Hardcover (Твердая обложка)
- Audiobook (Аудиокнига)

### Пользователи (Users)
- admin@bookshop.com (Admin)

## 🔧 Управление данными

### Добавление новых книг
```bash
POST /api/books
{
  "title": "Новая книга",
  "author": "Автор",
  "description": "Описание",
  "category": "Категория",
  "rating": 5,
  "stockCount": 10
}
```

### Добавление форматов
```bash
POST /api/bookformats
{
  "bookId": 1,
  "format": 0,
  "price": 15.0,
  "stockCount": 5
}
```

### Создание пользователей
```bash
POST /api/users
{
  "email": "user@example.com",
  "username": "username",
  "firstName": "Имя",
  "lastName": "Фамилия",
  "password": "password123"
}
```

## 🗑️ Очистка данных

### Через API
```bash
DELETE /api/data/clear
Authorization: Bearer <admin-token>
```

### Через SQL
```sql
DELETE FROM BookFormats;
DELETE FROM Books;
DELETE FROM Users;
```

## 📊 Мониторинг данных

### Проверка количества записей
```sql
SELECT 
    'Books' as TableName, COUNT(*) as Count FROM Books
UNION ALL
SELECT 
    'BookFormats' as TableName, COUNT(*) as Count FROM BookFormats
UNION ALL
SELECT 
    'Users' as TableName, COUNT(*) as Count FROM Users;
```

### Просмотр всех книг
```sql
SELECT Id, Title, Author, Category, Rating, StockCount 
FROM Books 
ORDER BY Title;
```

## 🎯 Лучшие практики

1. **Используйте API** для добавления данных в продакшене
2. **Используйте SQL скрипты** для массовых операций
3. **Регулярно делайте бэкапы** базы данных
4. **Не храните пароли** в открытом виде
5. **Используйте миграции** для изменений схемы

## 🔐 Безопасность

- Все операции с данными требуют авторизации
- Только админы могут очищать данные
- Пароли хешируются с помощью BCrypt
- Валидация данных на уровне API

## 📞 Поддержка

При проблемах с данными:
1. Проверьте логи приложения
2. Убедитесь в правильности подключения к БД
3. Проверьте права пользователя в SQL Server
4. Используйте SQL Server Management Studio для диагностики
