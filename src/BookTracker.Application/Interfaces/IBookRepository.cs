using BookTracker.Domain.Entities;

namespace BookTracker.Application.Interfaces;

public interface IBookRepository
{
    Task<List<Book>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<List<Book>> GetAllTrackedAsync(CancellationToken cancellationToken = default);
    Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Book book, CancellationToken cancellationToken = default);
    void Remove(Book book);

    Task<List<Review>> GetReviewsByBookIdAsync(Guid bookId, CancellationToken cancellationToken = default);
    Task AddReviewAsync(Review review, CancellationToken cancellationToken = default);

    Task<List<UserReadingList>> GetReadingListAsync(CancellationToken cancellationToken = default);
    Task<UserReadingList?> GetReadingListByBookIdAsync(Guid bookId, CancellationToken cancellationToken = default);
    Task AddReadingListItemAsync(UserReadingList item, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
