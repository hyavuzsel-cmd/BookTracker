using System.ComponentModel.DataAnnotations;
using BookTracker.Domain.Enums;

namespace BookTracker.Application.DTOs;

public class CreateBookRequest
{
    [Required(ErrorMessage = "Kitap adı zorunludur.")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yazar adı zorunludur.")]
    [StringLength(150)]
    public string Author { get; set; } = string.Empty;

    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [StringLength(50)]
    public string Genre { get; set; } = string.Empty;

    [Range(1, 50000, ErrorMessage = "Sayfa sayısı 1 ile 50000 arasında olmalıdır.")]
    public int PageCount { get; set; }
}

public class UpdateBookRequest
{
    [Required(ErrorMessage = "Kitap adı zorunludur.")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yazar adı zorunludur.")]
    [StringLength(150)]
    public string Author { get; set; } = string.Empty;

    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [StringLength(50)]
    public string Genre { get; set; } = string.Empty;

    [Range(1, 50000, ErrorMessage = "Sayfa sayısı 1 ile 50000 arasında olmalıdır.")]
    public int PageCount { get; set; }
}

public record BookResponse(
    Guid Id,
    string Title,
    string Author,
    string Description,
    string Genre,
    int PageCount,
    DateTime CreatedAt);

public class CreateReviewRequest
{
    [Range(1, 5, ErrorMessage = "Puan 1 ile 5 arasında olmalıdır.")]
    public int Rating { get; set; }

    [StringLength(1000)]
    public string Comment { get; set; } = string.Empty;
}

public record ReviewResponse(
    Guid Id,
    Guid BookId,
    int Rating,
    string Comment,
    DateTime CreatedAt);

public class UpsertReadingListRequest
{
    public ReadingStatus Status { get; set; } = ReadingStatus.WantToRead;

    [Range(1, 5, ErrorMessage = "Puan 1 ile 5 arasında olmalıdır.")]
    public int? Rating { get; set; }

    [StringLength(1000)]
    public string Notes { get; set; } = string.Empty;
}

public record ReadingListResponse(
    Guid Id,
    Guid BookId,
    string BookTitle,
    ReadingStatus Status,
    int? Rating,
    string Notes,
    DateTime UpdatedAt);
