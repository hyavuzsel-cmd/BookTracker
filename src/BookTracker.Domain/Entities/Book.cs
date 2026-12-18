namespace BookTracker.Domain.Entities;

public class Book
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public int PageCount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string? EmbeddingJson { get; set; }
    public string? EmbeddingModel { get; set; }

    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
