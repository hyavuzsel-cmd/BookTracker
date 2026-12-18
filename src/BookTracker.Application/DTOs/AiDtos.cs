namespace BookTracker.Application.DTOs;

public record BookSummaryResponse(
    Guid BookId,
    string Title,
    List<string> KeyPoints);
