using BookTracker.Application.DTOs;

namespace BookTracker.Application.Interfaces;

public interface IAIService
{
    Task<BookSummaryResponse> SummarizeBookAsync(
        BookResponse book,
        CancellationToken cancellationToken = default);
}
