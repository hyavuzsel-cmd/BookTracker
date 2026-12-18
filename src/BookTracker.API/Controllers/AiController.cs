using BookTracker.Application.DTOs;
using BookTracker.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookTracker.API.Controllers;

[ApiController]
[Route("api/ai")]
public class AiController : ControllerBase
{
    private readonly IBookService _bookService;
    private readonly IAIService _aiService;
    private readonly IRecommendationService _recommendationService;

    public AiController(
        IBookService bookService,
        IAIService aiService,
        IRecommendationService recommendationService)
    {
        _bookService = bookService;
        _aiService = aiService;
        _recommendationService = recommendationService;
    }

    [HttpPost("summarize/{bookId:guid}")]
    public async Task<ActionResult<BookSummaryResponse>> SummarizeBook(
        Guid bookId,
        CancellationToken cancellationToken)
    {
        var book = await _bookService.GetBookByIdAsync(bookId, cancellationToken);
        var summary = await _aiService.SummarizeBookAsync(book, cancellationToken);
        return Ok(summary);
    }

    [HttpPost("embeddings/sync")]
    public async Task<ActionResult<EmbeddingSyncResponse>> SyncEmbeddings(
        [FromQuery] bool forceRebuild = false,
        CancellationToken cancellationToken = default)
    {
        var result = await _recommendationService.SyncEmbeddingsAsync(forceRebuild, cancellationToken);
        return Ok(result);
    }

    [HttpPost("recommend")]
    public async Task<ActionResult<RecommendBooksResponse>> RecommendBooks(
        [FromBody] RecommendBooksRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _recommendationService.RecommendAsync(request, cancellationToken);
        return Ok(result);
    }
}
