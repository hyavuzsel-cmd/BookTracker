using BookTracker.Application.DTOs;
using BookTracker.Application.Interfaces;
using BookTracker.Application.Services;
using BookTracker.Domain.Entities;
using BookTracker.Domain.Enums;
using Moq;
using Xunit;

namespace BookTracker.Application.Tests;

public class BookServiceTests
{
    private readonly Mock<IBookRepository> _repoMock = new();
    private readonly BookService _sut;

    public BookServiceTests()
    {
        _sut = new BookService(_repoMock.Object);
    }

    [Fact]
    public async Task GetAllBooksAsync_ReturnsMappedBookResponses()
    {
        var books = new List<Book>
        {
            new() { Title = "Yabancı", Author = "Albert Camus", Genre = "Roman", PageCount = 112 },
            new() { Title = "Dava", Author = "Franz Kafka", Genre = "Roman", PageCount = 240 }
        };
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(books);

        var result = await _sut.GetAllBooksAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("Yabancı", result[0].Title);
        Assert.Equal("Dava", result[1].Title);
    }

    [Fact]
    public async Task GetBookByIdAsync_ExistingId_ReturnsBookResponse()
    {
        var book = new Book { Title = "Suç ve Ceza", Author = "Dostoyevski", Genre = "Klasik", PageCount = 687 };
        _repoMock.Setup(r => r.GetByIdAsync(book.Id, It.IsAny<CancellationToken>())).ReturnsAsync(book);

        var result = await _sut.GetBookByIdAsync(book.Id);

        Assert.Equal(book.Id, result.Id);
        Assert.Equal("Suç ve Ceza", result.Title);
    }

    [Fact]
    public async Task GetBookByIdAsync_UnknownId_ThrowsKeyNotFoundException()
    {
        _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Book?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _sut.GetBookByIdAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task CreateBookAsync_ValidRequest_TrimsFieldsAndSaves()
    {
        var request = new CreateBookRequest
        {
            Title = "  Suskunlar  ",
            Author = "  İhsan Oktay Anar  ",
            Description = "  Tarihi roman  ",
            Genre = "  Roman  ",
            PageCount = 272
        };

        var result = await _sut.CreateBookAsync(request);

        Assert.Equal("Suskunlar", result.Title);
        Assert.Equal("İhsan Oktay Anar", result.Author);
        Assert.Equal("Tarihi roman", result.Description);
        _repoMock.Verify(r => r.AddAsync(It.Is<Book>(b => b.Title == "Suskunlar"), It.IsAny<CancellationToken>()), Times.Once);
        _repoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData("", "Yazar", 100)]
    [InlineData("Kitap", "   ", 100)]
    [InlineData("Kitap", "Yazar", 0)]
    public async Task CreateBookAsync_InvalidInput_ThrowsArgumentException(string title, string author, int pageCount)
    {
        var request = new CreateBookRequest { Title = title, Author = author, PageCount = pageCount };

        await Assert.ThrowsAsync<ArgumentException>(() => _sut.CreateBookAsync(request));
    }

    [Fact]
    public async Task UpdateBookAsync_ExistingBook_UpdatesPropertiesAndSaves()
    {
        var book = new Book { Title = "Eski", Author = "Eski Yazar", PageCount = 100 };
        _repoMock.Setup(r => r.GetByIdAsync(book.Id, It.IsAny<CancellationToken>())).ReturnsAsync(book);

        var request = new UpdateBookRequest
        {
            Title = "  Yeni Ad  ",
            Author = "  Yeni Yazar  ",
            Description = "Yeni açıklama",
            Genre = "Deneme",
            PageCount = 180
        };

        await _sut.UpdateBookAsync(book.Id, request);

        Assert.Equal("Yeni Ad", book.Title);
        Assert.Equal("Yeni Yazar", book.Author);
        Assert.Equal(180, book.PageCount);
        _repoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateBookAsync_UnknownBook_ThrowsKeyNotFoundException()
    {
        _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Book?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _sut.UpdateBookAsync(Guid.NewGuid(), new UpdateBookRequest { Title = "A", Author = "B", PageCount = 10 }));
    }

    [Fact]
    public async Task DeleteBookAsync_ExistingBook_RemovesAndSaves()
    {
        var book = new Book { Title = "Silinecek", Author = "Yazar", PageCount = 50 };
        _repoMock.Setup(r => r.GetByIdAsync(book.Id, It.IsAny<CancellationToken>())).ReturnsAsync(book);

        await _sut.DeleteBookAsync(book.Id);

        _repoMock.Verify(r => r.Remove(book), Times.Once);
        _repoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteBookAsync_UnknownBook_ThrowsKeyNotFoundException()
    {
        _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Book?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _sut.DeleteBookAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task GetReviewsAsync_ExistingBook_ReturnsMappedReviews()
    {
        var bookId = Guid.NewGuid();
        _repoMock.Setup(r => r.ExistsAsync(bookId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _repoMock.Setup(r => r.GetReviewsByBookIdAsync(bookId, It.IsAny<CancellationToken>()))
            .ReturnsAsync([new Review { BookId = bookId, Rating = 5, Comment = "Harika" }]);

        var result = await _sut.GetReviewsAsync(bookId);

        var review = Assert.Single(result);
        Assert.Equal(5, review.Rating);
        Assert.Equal("Harika", review.Comment);
    }

    [Fact]
    public async Task GetReviewsAsync_UnknownBook_ThrowsKeyNotFoundException()
    {
        _repoMock.Setup(r => r.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _sut.GetReviewsAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task AddReviewAsync_ValidRequest_AddsReviewAndSaves()
    {
        var bookId = Guid.NewGuid();
        _repoMock.Setup(r => r.ExistsAsync(bookId, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _sut.AddReviewAsync(bookId, new CreateReviewRequest { Rating = 4, Comment = "  Güzel kitap  " });

        Assert.Equal(4, result.Rating);
        Assert.Equal("Güzel kitap", result.Comment);
        _repoMock.Verify(r => r.AddReviewAsync(It.IsAny<Review>(), It.IsAny<CancellationToken>()), Times.Once);
        _repoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public async Task AddReviewAsync_InvalidRating_ThrowsArgumentException(int invalidRating)
    {
        var bookId = Guid.NewGuid();
        _repoMock.Setup(r => r.ExistsAsync(bookId, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            _sut.AddReviewAsync(bookId, new CreateReviewRequest { Rating = invalidRating }));
    }

    [Fact]
    public async Task GetReadingListAsync_ReturnsMappedItems()
    {
        var book = new Book { Title = "Yabancı", Author = "Camus", PageCount = 112 };
        var items = new List<UserReadingList>
        {
            new() { BookId = book.Id, Book = book, Status = ReadingStatus.WantToRead, Rating = 5, Notes = "Not" }
        };
        _repoMock.Setup(r => r.GetReadingListAsync(It.IsAny<CancellationToken>())).ReturnsAsync(items);

        var result = await _sut.GetReadingListAsync();

        var item = Assert.Single(result);
        Assert.Equal("Yabancı", item.BookTitle);
        Assert.Equal(5, item.Rating);
    }

    [Fact]
    public async Task UpsertReadingListAsync_NewItem_AddsAndSaves()
    {
        var book = new Book { Title = "Dava", Author = "Kafka", PageCount = 240 };
        _repoMock.Setup(r => r.GetByIdAsync(book.Id, It.IsAny<CancellationToken>())).ReturnsAsync(book);
        _repoMock.Setup(r => r.GetReadingListByBookIdAsync(book.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserReadingList?)null);

        var result = await _sut.UpsertReadingListAsync(book.Id, new UpsertReadingListRequest
        {
            Status = ReadingStatus.WantToRead,
            Rating = 4,
            Notes = "  Okunacak  "
        });

        Assert.Equal("Dava", result.BookTitle);
        Assert.Equal("Okunacak", result.Notes);
        _repoMock.Verify(r => r.AddReadingListItemAsync(It.IsAny<UserReadingList>(), It.IsAny<CancellationToken>()), Times.Once);
        _repoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpsertReadingListAsync_ExistingItem_UpdatesAndSaves()
    {
        var book = new Book { Title = "Dava", Author = "Kafka", PageCount = 240 };
        var existing = new UserReadingList { BookId = book.Id, Status = ReadingStatus.WantToRead };
        var nextStatus = Enum.GetValues<ReadingStatus>().Last();

        _repoMock.Setup(r => r.GetByIdAsync(book.Id, It.IsAny<CancellationToken>())).ReturnsAsync(book);
        _repoMock.Setup(r => r.GetReadingListByBookIdAsync(book.Id, It.IsAny<CancellationToken>())).ReturnsAsync(existing);

        var result = await _sut.UpsertReadingListAsync(book.Id, new UpsertReadingListRequest
        {
            Status = nextStatus,
            Rating = 5,
            Notes = "Bitti"
        });

        Assert.Equal(nextStatus, result.Status);
        Assert.Equal(5, result.Rating);
        _repoMock.Verify(r => r.AddReadingListItemAsync(It.IsAny<UserReadingList>(), It.IsAny<CancellationToken>()), Times.Never);
        _repoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpsertReadingListAsync_InvalidStatusOrRating_ThrowsArgumentException()
    {
        var book = new Book { Title = "Dava", Author = "Kafka", PageCount = 240 };
        _repoMock.Setup(r => r.GetByIdAsync(book.Id, It.IsAny<CancellationToken>())).ReturnsAsync(book);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            _sut.UpsertReadingListAsync(book.Id, new UpsertReadingListRequest { Status = (ReadingStatus)999 }));

        await Assert.ThrowsAsync<ArgumentException>(() =>
            _sut.UpsertReadingListAsync(book.Id, new UpsertReadingListRequest { Status = ReadingStatus.WantToRead, Rating = 10 }));
    }
}
