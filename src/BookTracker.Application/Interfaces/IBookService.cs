using BookTracker.Application.DTOs;

namespace BookTracker.Application.Interfaces;

public interface IBookService
{
    Task<List<BookResponse>> GetAllBooksAsync(CancellationToken cancellationToken = default);
    Task<BookResponse> GetBookByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<BookResponse> CreateBookAsync(CreateBookRequest request, CancellationToken cancellationToken = default);
    Task UpdateBookAsync(Guid id, UpdateBookRequest request, CancellationToken cancellationToken = default);
    Task DeleteBookAsync(Guid id, CancellationToken cancellationToken = default);

    Task<List<ReviewResponse>> GetReviewsAsync(Guid bookId, CancellationToken cancellationToken = default);
    Task<ReviewResponse> AddReviewAsync(Guid bookId, CreateReviewRequest request, CancellationToken cancellationToken = default);

    Task<List<ReadingListResponse>> GetReadingListAsync(CancellationToken cancellationToken = default);
    Task<ReadingListResponse> UpsertReadingListAsync(Guid bookId, UpsertReadingListRequest request, CancellationToken cancellationToken = default);
}
