using System.Text.Json;
using BookTracker.Application.DTOs;
using BookTracker.Application.Interfaces;
using BookTracker.Domain.Entities;

namespace BookTracker.Application.Services;

public class RecommendationService : IRecommendationService
{
    private const int MinTopK = 1;
    private const int MaxTopK = 20;

    private readonly IBookRepository _bookRepository;
    private readonly IAIService _aiService;

    public RecommendationService(IBookRepository bookRepository, IAIService aiService)
    {
        _bookRepository = bookRepository;
        _aiService = aiService;
    }

    public async Task<EmbeddingSyncResponse> SyncEmbeddingsAsync(
        bool forceRebuild = false,
        CancellationToken cancellationToken = default)
    {
        var books = await _bookRepository.GetAllTrackedAsync(cancellationToken);
        var updatedCount = await EnsureEmbeddingsAsync(books, forceRebuild, cancellationToken);

        return new EmbeddingSyncResponse(
            TotalBooks: books.Count,
            UpdatedBooks: updatedCount,
            SkippedBooks: books.Count - updatedCount,
            EmbeddingModel: _aiService.EmbeddingModelName);
    }

    public async Task<RecommendBooksResponse> RecommendAsync(
        RecommendBooksRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.TopK is < MinTopK or > MaxTopK)
        {
            throw new ArgumentException($"TopK değeri {MinTopK} ile {MaxTopK} arasında olmalıdır.");
        }

        var hasQuery = !string.IsNullOrWhiteSpace(request.Query);
        var hasBookId = request.BookId.HasValue;

        if (hasQuery == hasBookId)
        {
            throw new ArgumentException("query veya bookId alanlarından yalnızca biri girilmelidir.");
        }

        var books = await _bookRepository.GetAllTrackedAsync(cancellationToken);

        Book? sourceBook = null;
        if (hasBookId)
        {
            sourceBook = books.FirstOrDefault(b => b.Id == request.BookId!.Value)
                ?? throw new KeyNotFoundException($"ID'si {request.BookId} olan kitap bulunamadı.");
        }

        if (books.Count == 0)
        {
            return new RecommendBooksResponse(
                Mode: hasQuery ? "query" : "book",
                Query: request.Query,
                SourceBookId: request.BookId,
                EmbeddingModel: _aiService.EmbeddingModelName,
                IndexedBookCount: 0,
                Recommendations: []);
        }

        await EnsureEmbeddingsAsync(books, forceRebuild: false, cancellationToken);

        float[] targetVector;
        IEnumerable<Book> candidates;

        if (hasQuery)
        {
            targetVector = await _aiService.GenerateEmbeddingAsync(
                BuildQueryEmbeddingText(request.Query!),
                cancellationToken);
            candidates = books;
        }
        else
        {
            targetVector = TryParseEmbedding(sourceBook!.EmbeddingJson)
                ?? throw new InvalidOperationException("Kaynak kitap için geçerli embedding bulunamadı.");
            candidates = books.Where(b => b.Id != sourceBook.Id);
        }

        var ranked = candidates
            .Select(book => new
            {
                Book = book,
                Vector = TryParseEmbedding(book.EmbeddingJson)
            })
            .Where(item => item.Vector is not null && item.Vector.Length == targetVector.Length)
            .Select(item => new RecommendedBookItem(
                BookId: item.Book.Id,
                Title: item.Book.Title,
                Author: item.Book.Author,
                Genre: item.Book.Genre,
                SimilarityScore: Math.Round(VectorMath.CosineSimilarity(targetVector, item.Vector!), 4)))
            .OrderByDescending(item => item.SimilarityScore)
            .Take(request.TopK)
            .ToList();

        var indexedCount = books.Count(b =>
            TryParseEmbedding(b.EmbeddingJson) is not null &&
            string.Equals(b.EmbeddingModel, _aiService.EmbeddingModelName, StringComparison.Ordinal));

        return new RecommendBooksResponse(
            Mode: hasQuery ? "query" : "book",
            Query: hasQuery ? request.Query!.Trim() : null,
            SourceBookId: hasBookId ? sourceBook!.Id : null,
            EmbeddingModel: _aiService.EmbeddingModelName,
            IndexedBookCount: indexedCount,
            Recommendations: ranked);
    }

    private async Task<int> EnsureEmbeddingsAsync(
        List<Book> books,
        bool forceRebuild,
        CancellationToken cancellationToken)
    {
        var updatedCount = 0;

        foreach (var book in books)
        {
            var hasValidVector = !forceRebuild && TryParseEmbedding(book.EmbeddingJson) is not null;
            var modelMatches = string.Equals(book.EmbeddingModel, _aiService.EmbeddingModelName, StringComparison.Ordinal);

            if (hasValidVector && modelMatches)
            {
                continue;
            }

            var vector = await _aiService.GenerateEmbeddingAsync(
                BuildDocumentEmbeddingText(book),
                cancellationToken);

            book.EmbeddingJson = JsonSerializer.Serialize(vector);
            book.EmbeddingModel = _aiService.EmbeddingModelName;
            updatedCount++;
        }

        if (updatedCount > 0)
        {
            await _bookRepository.SaveChangesAsync(cancellationToken);
        }

        return updatedCount;
    }

    private static string BuildDocumentEmbeddingText(Book book)
    {
        var title = string.IsNullOrWhiteSpace(book.Title) ? "none" : book.Title.Trim();
        var description = string.IsNullOrWhiteSpace(book.Description)
            ? "Açıklama girilmemiş."
            : book.Description.Trim();

        return $"title: {title} | text: Yazar: {book.Author}. Tür: {book.Genre}. Açıklama: {description}";
    }

    private static string BuildQueryEmbeddingText(string query) =>
        $"task: search result | query: {query.Trim()}";

    private static float[]? TryParseEmbedding(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            var vector = JsonSerializer.Deserialize<float[]>(json);
            return vector is { Length: > 0 } ? vector : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
