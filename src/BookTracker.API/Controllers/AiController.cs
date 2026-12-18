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

    public AiController(IBookService bookService, IAIService aiService)
    {
        _bookService = bookService;
        _aiService = aiService;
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
}
