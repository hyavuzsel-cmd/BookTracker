using BookTracker.Application.DTOs;
using BookTracker.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookTracker.API.Controllers;

[ApiController]
[Route("api/reading-list")]
public class ReadingListController : ControllerBase
{
    private readonly IBookService _bookService;

    public ReadingListController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ReadingListResponse>>> GetReadingList(
        CancellationToken cancellationToken)
    {
        var items = await _bookService.GetReadingListAsync(cancellationToken);
        return Ok(items);
    }

    [HttpPut("{bookId:guid}")]
    public async Task<ActionResult<ReadingListResponse>> UpsertReadingList(
        Guid bookId,
        [FromBody] UpsertReadingListRequest request,
        CancellationToken cancellationToken)
    {
        var item = await _bookService.UpsertReadingListAsync(bookId, request, cancellationToken);
        return Ok(item);
    }
}
