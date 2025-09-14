USE BookShopDb;
GO

INSERT INTO Books (Title, Author, Description, CoverUrl, Path, Category, Rating, StockCount, CreatedAt, UpdatedAt)
VALUES 
    ('The Pragmatic Programmer', 'Andy Hunt & Dave Thomas', 'Classic guide for software developers covering timeless principles.', 'https://covers.openlibrary.org/b/id/8091016-L.jpg', '/docs/programming/the-pragmatic-programmer', 'Programming', 5, 12, GETUTCDATE(), GETUTCDATE()),
    ('Clean Code', 'Robert C. Martin', 'A handbook of agile software craftsmanship.', 'https://covers.openlibrary.org/b/id/9642212-L.jpg', '/docs/programming/clean-code', 'Programming', 4, 8, GETUTCDATE(), GETUTCDATE()),
    ('Atomic Habits', 'James Clear', 'An easy and proven way to build good habits and break bad ones.', 'https://covers.openlibrary.org/b/id/9871297-L.jpg', '/docs/self-help/atomic-habits', 'Self-help', 5, 20, GETUTCDATE(), GETUTCDATE()),
    ('Sapiens: A Brief History of Humankind', 'Yuval Noah Harari', 'An exploration of the history and impact of Homo sapiens.', 'https://covers.openlibrary.org/b/id/10595809-L.jpg', '/docs/history/sapiens-a-briefhistory-of-humankind', 'History', 4, 5, GETUTCDATE(), GETUTCDATE()),
    ('1984', 'George Orwell', 'A dystopian novel about totalitarianism and surveillance.', 'https://covers.openlibrary.org/b/id/11110286-L.jpg', '/docs/fiction/1984', 'Fiction', 5, 30, GETUTCDATE(), GETUTCDATE());


INSERT INTO BookFormats (BookId, Format, Language, Price, CoverUrl, StockCount, FileSizeMB, Pages, CreatedAt, UpdatedAt)
VALUES 

    (1, 0, 'en', 15.0, 'https://covers.openlibrary.org/b/id/8091016-L.jpg', 10, 5, NULL, GETUTCDATE(), GETUTCDATE()),
    (1, 2, 'en', 25.0, 'https://covers.openlibrary.org/b/id/8091016-L.jpg', 2, NULL, 320, GETUTCDATE(), GETUTCDATE()),
    

    (2, 0, 'en', 12.0, 'https://covers.openlibrary.org/b/id/9642212-L.jpg', 6, 4, NULL, GETUTCDATE(), GETUTCDATE()),
    (2, 3, 'en', 35.0, 'https://covers.openlibrary.org/b/id/9642212-L.jpg', 2, NULL, 464, GETUTCDATE(), GETUTCDATE()),
    

    (3, 0, 'en', 10.0, 'https://covers.openlibrary.org/b/id/9871297-L.jpg', 15, 3, NULL, GETUTCDATE(), GETUTCDATE()),
    (3, 1, 'en', 20.0, 'https://covers.openlibrary.org/b/id/9871297-L.jpg', 5, NULL, NULL, GETUTCDATE(), GETUTCDATE()),


    (4, 2, 'en', 18.0, 'https://covers.openlibrary.org/b/id/10595809-L.jpg', 5, NULL, 512, GETUTCDATE(), GETUTCDATE()),
    

    (5, 0, 'en', 8.0, 'https://covers.openlibrary.org/b/id/11110286-L.jpg', 20, 2, NULL, GETUTCDATE(), GETUTCDATE()),
    (5, 2, 'en', 15.0, 'https://covers.openlibrary.org/b/id/11110286-L.jpg', 10, NULL, 328, GETUTCDATE(), GETUTCDATE());


INSERT INTO Users (Email, Username, FirstName, LastName, PasswordHash, Role, IsActive, CreatedAt, UpdatedAt)
VALUES ('admin@bookshop.com', 'admin', 'Admin', 'User', '$2a$11$1lpFKjkI/9T83pA8u.0DCOkrVPNWH42mNt439ro5MMc07zZQQ3aTy', 1, 1, GETUTCDATE(), GETUTCDATE());

PRINT 'Data seeded successfully!';
GO
