using backend.DTOs;

namespace backend.Services.Interfaces;

public interface IReviewService
{
    Task<IEnumerable<ReviewDto>> GetReviewsByBookIdAsync(int bookId);
    Task<ReviewDto?> GetReviewByIdAsync(int id);
    Task<ReviewDto> CreateReviewAsync(int userId, CreateReviewDto createReviewDto);
    Task<ReviewDto?> UpdateReviewAsync(int id, int userId, UpdateReviewDto updateReviewDto);
    Task<bool> DeleteReviewAsync(int id, int userId);
    Task<bool> UserHasReviewedBookAsync(int userId, int bookId);
}
