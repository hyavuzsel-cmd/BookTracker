using BookTracker.Application.DTOs;
using BookTracker.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookTracker.API.Controllers;

[ApiController]
[Route("api/books/{bookId:guid}/reviews")]
public class ReviewsController : ControllerBase
{
    private readonly IBookService _bookService;

    public ReviewsController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ReviewResponse>>> GetReviews(
        Guid bookId,
        CancellationToken cancellationToken)
    {
        var reviews = await _bookService.GetReviewsAsync(bookId, cancellationToken);
        return Ok(reviews);
    }

    [HttpPost]
    public async Task<ActionResult<ReviewResponse>> AddReview(
        Guid bookId,
        [FromBody] CreateReviewRequest request,
        CancellationToken cancellationToken)
    {
        var created = await _bookService.AddReviewAsync(bookId, request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, created);
    }
}
