using backend.Data;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services
{
    public class DataSeedService
    {
        private readonly BookShopDbContext _context;

        public DataSeedService(BookShopDbContext context)
        {
            _context = context;
        }

        public async Task SeedDataAsync()
        {
            if (await _context.Books.AnyAsync())
            {
                return;
            }

            var books = new List<Book>
            {
                new Book
                {
                    Title = "The Pragmatic Programmer",
                    Author = "Andy Hunt & Dave Thomas",
                    Description = "Classic guide for software developers covering timeless principles.",
                    CoverUrl = "https://covers.openlibrary.org/b/id/8091016-L.jpg",
                    Path = "/docs/programming/the-pragmatic-programmer",
                    Category = "Programming",
                    Rating = 5,
                    StockCount = 12
                },
                new Book
                {
                    Title = "Clean Code",
                    Author = "Robert C. Martin",
                    Description = "A handbook of agile software craftsmanship.",
                    CoverUrl = "https://covers.openlibrary.org/b/id/9642212-L.jpg",
                    Path = "/docs/programming/clean-code",
                    Category = "Programming",
                    Rating = 4,
                    StockCount = 8
                },
                new Book
                {
                    Title = "Atomic Habits",
                    Author = "James Clear",
                    Description = "An easy and proven way to build good habits and break bad ones.",
                    CoverUrl = "https://covers.openlibrary.org/b/id/9871297-L.jpg",
                    Path = "/docs/self-help/atomic-habits",
                    Category = "Self-help",
                    Rating = 5,
                    StockCount = 20
                },
                new Book
                {
                    Title = "Sapiens: A Brief History of Humankind",
                    Author = "Yuval Noah Harari",
                    Description = "An exploration of the history and impact of Homo sapiens.",
                    CoverUrl = "https://covers.openlibrary.org/b/id/10595809-L.jpg",
                    Path = "/docs/history/sapiens-a-briefhistory-of-humankind",
                    Category = "History",
                    Rating = 4,
                    StockCount = 5
                },
                new Book
                {
                    Title = "1984",
                    Author = "George Orwell",
                    Description = "A dystopian novel about totalitarianism and surveillance.",
                    CoverUrl = "https://covers.openlibrary.org/b/id/11110286-L.jpg",
                    Path = "/docs/fiction/1984",
                    Category = "Fiction",
                    Rating = 5,
                    StockCount = 30
                }
            };

            _context.Books.AddRange(books);
            await _context.SaveChangesAsync();

            var bookFormats = new List<BookFormat>
            {
                new BookFormat { BookId = 1, Format = BookFormatType.Ebook, Language = "en", Price = 15, CoverUrl = "https://covers.openlibrary.org/b/id/8091016-L.jpg", StockCount = 10, FileSizeMB = 5 },
                new BookFormat { BookId = 1, Format = BookFormatType.Paperback, Language = "en", Price = 25, CoverUrl = "https://covers.openlibrary.org/b/id/8091016-L.jpg", StockCount = 2, Pages = 320 },
                
                new BookFormat { BookId = 2, Format = BookFormatType.Ebook, Language = "en", Price = 12, CoverUrl = "https://covers.openlibrary.org/b/id/9642212-L.jpg", StockCount = 6, FileSizeMB = 4 },
                new BookFormat { BookId = 2, Format = BookFormatType.Hardcover, Language = "en", Price = 35, CoverUrl = "https://covers.openlibrary.org/b/id/9642212-L.jpg", StockCount = 2, Pages = 464 },
                
                new BookFormat { BookId = 3, Format = BookFormatType.Ebook, Language = "en", Price = 10, CoverUrl = "https://covers.openlibrary.org/b/id/9871297-L.jpg", StockCount = 15, FileSizeMB = 3 },
                new BookFormat { BookId = 3, Format = BookFormatType.Audiobook, Language = "en", Price = 20, CoverUrl = "https://covers.openlibrary.org/b/id/9871297-L.jpg", StockCount = 5 },
                

                new BookFormat { BookId = 4, Format = BookFormatType.Paperback, Language = "en", Price = 18, CoverUrl = "https://covers.openlibrary.org/b/id/10595809-L.jpg", StockCount = 5, Pages = 512 },
                

                new BookFormat { BookId = 5, Format = BookFormatType.Ebook, Language = "en", Price = 8, CoverUrl = "https://covers.openlibrary.org/b/id/11110286-L.jpg", StockCount = 20, FileSizeMB = 2 },
                new BookFormat { BookId = 5, Format = BookFormatType.Paperback, Language = "en", Price = 15, CoverUrl = "https://covers.openlibrary.org/b/id/11110286-L.jpg", StockCount = 10, Pages = 328 }
            };

            _context.BookFormats.AddRange(bookFormats);
            await _context.SaveChangesAsync();


            var adminUser = new User
            {
                Email = "admin@bookshop.com",
                Username = "admin",
                FirstName = "Admin",
                LastName = "User",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                Role = UserRole.Admin,
                IsActive = true
            };

            _context.Users.Add(adminUser);
            await _context.SaveChangesAsync();
        }
    }
}