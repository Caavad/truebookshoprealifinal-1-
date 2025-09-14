using AutoMapper;
using backend.Data;
using backend.DTOs;
using backend.Models;
using backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class BookService : IBookService
{
    private readonly BookShopDbContext _context;
    private readonly IMapper _mapper;

    public BookService(BookShopDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IEnumerable<BookDto>> GetAllBooksAsync()
    {
        var books = await _context.Books
            .Include(b => b.Formats)
            .ToListAsync();
        
        return _mapper.Map<IEnumerable<BookDto>>(books);
    }

    public async Task<BookDto?> GetBookByIdAsync(int id)
    {
        var book = await _context.Books
            .Include(b => b.Formats)
            .FirstOrDefaultAsync(b => b.Id == id);
        
        return book != null ? _mapper.Map<BookDto>(book) : null;
    }

    public async Task<IEnumerable<BookDto>> GetBooksByCategoryAsync(string category)
    {
        var books = await _context.Books
            .Include(b => b.Formats)
            .Where(b => b.Category.ToLower() == category.ToLower())
            .ToListAsync();
        
        return _mapper.Map<IEnumerable<BookDto>>(books);
    }

    public async Task<IEnumerable<BookDto>> SearchBooksAsync(string searchTerm)
    {
        var books = await _context.Books
            .Include(b => b.Formats)
            .Where(b => b.Title.Contains(searchTerm) || 
                       b.Author.Contains(searchTerm) || 
                       b.Description.Contains(searchTerm))
            .ToListAsync();
        
        return _mapper.Map<IEnumerable<BookDto>>(books);
    }

    public async Task<BookDto> CreateBookAsync(CreateBookDto createBookDto)
    {
        var book = _mapper.Map<Book>(createBookDto);
        book.CreatedAt = DateTime.UtcNow;
        book.UpdatedAt = DateTime.UtcNow;

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        foreach (var formatDto in createBookDto.Formats)
        {
            var format = _mapper.Map<BookFormat>(formatDto);
            format.BookId = book.Id;
            format.CreatedAt = DateTime.UtcNow;
            format.UpdatedAt = DateTime.UtcNow;
            _context.BookFormats.Add(format);
        }

        await _context.SaveChangesAsync();

        return await GetBookByIdAsync(book.Id) ?? throw new InvalidOperationException("Failed to retrieve created book");
    }

    public async Task<BookDto?> UpdateBookAsync(int id, UpdateBookDto updateBookDto)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null) return null;

        _mapper.Map(updateBookDto, book);
        book.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await GetBookByIdAsync(id);
    }

    public async Task<bool> DeleteBookAsync(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null) return false;

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<string>> GetCategoriesAsync()
    {
        return await _context.Books
            .Select(b => b.Category)
            .Distinct()
            .ToListAsync();
    }
}