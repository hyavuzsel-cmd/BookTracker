using BookTracker.Application.DTOs;

namespace BookTracker.Application.Interfaces;

public interface IAIService
{
    string EmbeddingModelName { get; }

    Task<BookSummaryResponse> SummarizeBookAsync(
        BookResponse book,
        CancellationToken cancellationToken = default);

    Task<float[]> GenerateEmbeddingAsync(
        string text,
        CancellationToken cancellationToken = default);
}
