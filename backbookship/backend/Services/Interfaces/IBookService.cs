using backend.DTOs;

namespace backend.Services.Interfaces;

public interface IBookService
{
    Task<IEnumerable<BookDto>> GetAllBooksAsync();
    Task<BookDto?> GetBookByIdAsync(int id);
    Task<IEnumerable<BookDto>> GetBooksByCategoryAsync(string category);
    Task<IEnumerable<BookDto>> SearchBooksAsync(string searchTerm);
    Task<BookDto> CreateBookAsync(CreateBookDto createBookDto);
    Task<BookDto?> UpdateBookAsync(int id, UpdateBookDto updateBookDto);
    Task<bool> DeleteBookAsync(int id);
    Task<IEnumerable<string>> GetCategoriesAsync();
}
