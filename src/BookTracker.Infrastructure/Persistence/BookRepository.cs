using BookTracker.Application.Interfaces;
using BookTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookTracker.Infrastructure.Persistence;

public class BookRepository : IBookRepository
{
    private readonly AppDbContext _context;

    public BookRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Book>> GetAllAsync(CancellationToken cancellationToken = default) =>
        _context.Books
            .AsNoTracking()
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(cancellationToken);

    public Task<List<Book>> GetAllTrackedAsync(CancellationToken cancellationToken = default) =>
        _context.Books
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(cancellationToken);

    public Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.Books
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.Books.AnyAsync(b => b.Id == id, cancellationToken);

    public async Task AddAsync(Book book, CancellationToken cancellationToken = default)
    {
        await _context.Books.AddAsync(book, cancellationToken);
    }

    public void Remove(Book book)
    {
        _context.Books.Remove(book);
    }

    public Task<List<Review>> GetReviewsByBookIdAsync(Guid bookId, CancellationToken cancellationToken = default) =>
        _context.Reviews
            .AsNoTracking()
            .Where(r => r.BookId == bookId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task AddReviewAsync(Review review, CancellationToken cancellationToken = default)
    {
        await _context.Reviews.AddAsync(review, cancellationToken);
    }

    public Task<List<UserReadingList>> GetReadingListAsync(CancellationToken cancellationToken = default) =>
        _context.ReadingList
            .AsNoTracking()
            .Include(r => r.Book)
            .OrderByDescending(r => r.UpdatedAt)
            .ToListAsync(cancellationToken);

    public Task<UserReadingList?> GetReadingListByBookIdAsync(Guid bookId, CancellationToken cancellationToken = default) =>
        _context.ReadingList
            .FirstOrDefaultAsync(r => r.BookId == bookId, cancellationToken);

    public async Task AddReadingListItemAsync(UserReadingList item, CancellationToken cancellationToken = default)
    {
        await _context.ReadingList.AddAsync(item, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}
