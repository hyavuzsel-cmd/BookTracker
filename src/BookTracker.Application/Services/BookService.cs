using BookTracker.Application.DTOs;
using BookTracker.Application.Interfaces;
using BookTracker.Domain.Entities;

namespace BookTracker.Application.Services;

public class BookService : IBookService
{
    private const int MinRating = 1;
    private const int MaxRating = 5;
    private const int MinPageCount = 1;

    private readonly IBookRepository _repository;

    public BookService(IBookRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<BookResponse>> GetAllBooksAsync(CancellationToken cancellationToken = default)
    {
        var books = await _repository.GetAllAsync(cancellationToken);
        return books.Select(MapToBookResponse).ToList();
    }

    public async Task<BookResponse> GetBookByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var book = await _repository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Kitap bulunamadı: {id}");

        return MapToBookResponse(book);
    }

    public async Task<BookResponse> CreateBookAsync(CreateBookRequest request, CancellationToken cancellationToken = default)
    {
        ValidateBookInput(request.Title, request.Author, request.PageCount);

        var book = new Book
        {
            Title = request.Title.Trim(),
            Author = request.Author.Trim(),
            Description = request.Description?.Trim() ?? string.Empty,
            Genre = request.Genre?.Trim() ?? string.Empty,
            PageCount = request.PageCount
        };

        await _repository.AddAsync(book, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return MapToBookResponse(book);
    }

    public async Task UpdateBookAsync(Guid id, UpdateBookRequest request, CancellationToken cancellationToken = default)
    {
        ValidateBookInput(request.Title, request.Author, request.PageCount);

        var book = await _repository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Kitap bulunamadı: {id}");

        book.Title = request.Title.Trim();
        book.Author = request.Author.Trim();
        book.Description = request.Description?.Trim() ?? string.Empty;
        book.Genre = request.Genre?.Trim() ?? string.Empty;
        book.PageCount = request.PageCount;

        await _repository.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteBookAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var book = await _repository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Kitap bulunamadı: {id}");

        _repository.Remove(book);
        await _repository.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<ReviewResponse>> GetReviewsAsync(Guid bookId, CancellationToken cancellationToken = default)
    {
        if (!await _repository.ExistsAsync(bookId, cancellationToken))
        {
            throw new KeyNotFoundException($"Kitap bulunamadı: {bookId}");
        }

        var reviews = await _repository.GetReviewsByBookIdAsync(bookId, cancellationToken);
        return reviews.Select(MapToReviewResponse).ToList();
    }

    public async Task<ReviewResponse> AddReviewAsync(Guid bookId, CreateReviewRequest request, CancellationToken cancellationToken = default)
    {
        if (!await _repository.ExistsAsync(bookId, cancellationToken))
        {
            throw new KeyNotFoundException($"Kitap bulunamadı: {bookId}");
        }

        ValidateRating(request.Rating);

        var review = new Review
        {
            BookId = bookId,
            Rating = request.Rating,
            Comment = request.Comment?.Trim() ?? string.Empty
        };

        await _repository.AddReviewAsync(review, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return MapToReviewResponse(review);
    }

    public async Task<List<ReadingListResponse>> GetReadingListAsync(CancellationToken cancellationToken = default)
    {
        var items = await _repository.GetReadingListAsync(cancellationToken);
        return items.Select(item => MapToReadingListResponse(item, item.Book?.Title ?? string.Empty)).ToList();
    }

    public async Task<ReadingListResponse> UpsertReadingListAsync(Guid bookId, UpsertReadingListRequest request, CancellationToken cancellationToken = default)
    {
        var book = await _repository.GetByIdAsync(bookId, cancellationToken)
            ?? throw new KeyNotFoundException($"Kitap bulunamadı: {bookId}");

        if (!Enum.IsDefined(request.Status))
        {
            throw new ArgumentException("Geçersiz okuma durumu.");
        }

        if (request.Rating.HasValue)
        {
            ValidateRating(request.Rating.Value);
        }

        var existing = await _repository.GetReadingListByBookIdAsync(bookId, cancellationToken);
        if (existing is null)
        {
            existing = new UserReadingList
            {
                BookId = bookId,
                Status = request.Status,
                Rating = request.Rating,
                Notes = request.Notes?.Trim() ?? string.Empty,
                UpdatedAt = DateTime.UtcNow
            };
            await _repository.AddReadingListItemAsync(existing, cancellationToken);
        }
        else
        {
            existing.Status = request.Status;
            existing.Rating = request.Rating;
            existing.Notes = request.Notes?.Trim() ?? string.Empty;
            existing.UpdatedAt = DateTime.UtcNow;
        }

        await _repository.SaveChangesAsync(cancellationToken);
        return MapToReadingListResponse(existing, book.Title);
    }

    private static void ValidateBookInput(string title, string author, int pageCount)
    {
        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author))
        {
            throw new ArgumentException("Kitap adı ve yazar adı boş olamaz.");
        }

        if (pageCount < MinPageCount)
        {
            throw new ArgumentException("Sayfa sayısı en az 1 olmalıdır.");
        }
    }

    private static void ValidateRating(int rating)
    {
        if (rating < MinRating || rating > MaxRating)
        {
            throw new ArgumentException($"Puan {MinRating} ile {MaxRating} arasında olmalıdır.");
        }
    }

    private static BookResponse MapToBookResponse(Book book) =>
        new(book.Id, book.Title, book.Author, book.Description, book.Genre, book.PageCount, book.CreatedAt);

    private static ReviewResponse MapToReviewResponse(Review review) =>
        new(review.Id, review.BookId, review.Rating, review.Comment, review.CreatedAt);

    private static ReadingListResponse MapToReadingListResponse(UserReadingList item, string bookTitle) =>
        new(item.Id, item.BookId, bookTitle, item.Status, item.Rating, item.Notes, item.UpdatedAt);
}
