namespace BookTracker.Application.DTOs;

public record BookSummaryResponse(
    Guid BookId,
    string Title,
    List<string> KeyPoints);

public record EmbeddingSyncResponse(
    int TotalBooks,
    int UpdatedBooks,
    int SkippedBooks,
    string EmbeddingModel);

public record RecommendBooksRequest(
    string? Query = null,
    Guid? BookId = null,
    int TopK = 3);

public record RecommendedBookItem(
    Guid BookId,
    string Title,
    string Author,
    string Genre,
    double SimilarityScore);

public record RecommendBooksResponse(
    string Mode,
    string? Query,
    Guid? SourceBookId,
    string EmbeddingModel,
    int IndexedBookCount,
    List<RecommendedBookItem> Recommendations);
