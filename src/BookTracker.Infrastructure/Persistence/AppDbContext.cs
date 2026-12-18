using BookTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookTracker.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<UserReadingList> ReadingList => Set<UserReadingList>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Kitap tablosu kuralları
        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(b => b.Id);
            entity.Property(b => b.Title).IsRequired().HasMaxLength(200);
            entity.Property(b => b.Author).IsRequired().HasMaxLength(150);
            entity.Property(b => b.Genre).HasMaxLength(50);
            entity.Property(b => b.EmbeddingModel).HasMaxLength(100);
        });

        // İnceleme tablosu ve 1-Çok ilişki kuralı
        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Rating).IsRequired();
            entity.Property(r => r.Comment).HasMaxLength(1000);

            entity.HasOne(r => r.Book)
                  .WithMany(b => b.Reviews)
                  .HasForeignKey(r => r.BookId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Okuma listesi tablosu (her kitap listede en fazla bir kez yer alır)
        modelBuilder.Entity<UserReadingList>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Status).IsRequired();
            entity.Property(r => r.Notes).HasMaxLength(1000);

            entity.HasOne(r => r.Book)
                  .WithOne()
                  .HasForeignKey<UserReadingList>(r => r.BookId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
