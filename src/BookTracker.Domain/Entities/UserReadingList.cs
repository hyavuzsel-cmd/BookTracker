using BookTracker.Domain.Enums;

namespace BookTracker.Domain.Entities;

public class UserReadingList
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid BookId { get; set; }
    public ReadingStatus Status { get; set; } = ReadingStatus.WantToRead;
    public int? Rating { get; set; } // İsteğe bağlı 1 - 5 arası puan
    public string Notes { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Book? Book { get; set; }
}
