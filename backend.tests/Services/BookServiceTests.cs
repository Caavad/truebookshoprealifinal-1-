using AutoMapper;
using backend.Data;
using backend.DTOs;
using backend.Models;
using backend.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace backend.tests.Services;

public class BookServiceTests : IDisposable
{
    private readonly BookShopDbContext _context;
    private readonly BookService _bookService;
    private readonly IMapper _mapper;

    public BookServiceTests()
    {
        var options = new DbContextOptionsBuilder<BookShopDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new BookShopDbContext(options);

        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<backend.Mappings.MappingProfile>();
        });
        _mapper = config.CreateMapper();

        _bookService = new BookService(_context, _mapper);

        SeedTestData();
    }

    [Fact]
    public async Task GetAllBooksAsync_ShouldReturnAllBooks()
    {
        // Act
        var result = await _bookService.GetAllBooksAsync();

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(b => b.Title == "Test Book 1");
        result.Should().Contain(b => b.Title == "Test Book 2");
    }

    [Fact]
    public async Task GetBookByIdAsync_WithValidId_ShouldReturnBook()
    {
        var result = await _bookService.GetBookByIdAsync(1);

        result.Should().NotBeNull();
        result!.Title.Should().Be("Test Book 1");
        result.Author.Should().Be("Test Author 1");
    }

    [Fact]
    public async Task GetBookByIdAsync_WithInvalidId_ShouldReturnNull()
    {

        var result = await _bookService.GetBookByIdAsync(999);


        result.Should().BeNull();
    }

    [Fact]
    public async Task GetBooksByCategoryAsync_WithValidCategory_ShouldReturnBooks()
    {
        var result = await _bookService.GetBooksByCategoryAsync("Programming");

        result.Should().HaveCount(1);
        result.Should().Contain(b => b.Title == "Test Book 1");
    }

    [Fact]
    public async Task SearchBooksAsync_WithValidSearchTerm_ShouldReturnMatchingBooks()
    {

        var result = await _bookService.SearchBooksAsync("Test Book 1");


        result.Should().HaveCount(1);
        result.Should().Contain(b => b.Title == "Test Book 1");
    }

    [Fact]
    public async Task CreateBookAsync_WithValidData_ShouldCreateBook()
    {
        var createBookDto = new CreateBookDto
        {
            Title = "New Book",
            Author = "New Author",
            Description = "New Description",
            Category = "Fiction",
            Rating = 4.5m,
            StockCount = 10,
            Path = "/books/new-book",
            CoverUrl = "https://example.com/cover.jpg",
            Formats = new List<CreateBookFormatDto>
            {
                new CreateBookFormatDto
                {
                    Format = "ebook",
                    Language = "en",
                    Price = 15.99m,
                    StockCount = 10
                }
            }
        };

        var result = await _bookService.CreateBookAsync(createBookDto);

        result.Should().NotBeNull();
        result.Title.Should().Be("New Book");
        result.Author.Should().Be("New Author");
        result.Formats.Should().HaveCount(1);
    }

    [Fact]
    public async Task UpdateBookAsync_WithValidData_ShouldUpdateBook()
    {
        var updateBookDto = new UpdateBookDto
        {
            Title = "Updated Book",
            Author = "Updated Author",
            Description = "Updated Description",
            Category = "Programming",
            Rating = 5.0m,
            StockCount = 15,
            Path = "/books/updated-book",
            CoverUrl = "https://example.com/updated-cover.jpg"
        };


        var result = await _bookService.UpdateBookAsync(1, updateBookDto);


        result.Should().NotBeNull();
        result!.Title.Should().Be("Updated Book");
        result.Author.Should().Be("Updated Author");
    }

    [Fact]
    public async Task DeleteBookAsync_WithValidId_ShouldDeleteBook()
    {
        var result = await _bookService.DeleteBookAsync(1);


        result.Should().BeTrue();
        var deletedBook = await _context.Books.FindAsync(1);
        deletedBook.Should().BeNull();
    }

    [Fact]
    public async Task GetCategoriesAsync_ShouldReturnAllCategories()
    {

        var result = await _bookService.GetCategoriesAsync();


        result.Should().HaveCount(2);
        result.Should().Contain("Programming");
        result.Should().Contain("Fiction");
    }

    private void SeedTestData()
    {
        var books = new List<Book>
        {
            new Book
            {
                Id = 1,
                Title = "Test Book 1",
                Author = "Test Author 1",
                Description = "Test Description 1",
                Category = "Programming",
                Rating = 4.5m,
                StockCount = 10,
                Path = "/books/test-book-1",
                CoverUrl = "https://example.com/cover1.jpg",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Book
            {
                Id = 2,
                Title = "Test Book 2",
                Author = "Test Author 2",
                Description = "Test Description 2",
                Category = "Fiction",
                Rating = 4.0m,
                StockCount = 5,
                Path = "/books/test-book-2",
                CoverUrl = "https://example.com/cover2.jpg",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };

        _context.Books.AddRange(books);
        _context.SaveChanges();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}