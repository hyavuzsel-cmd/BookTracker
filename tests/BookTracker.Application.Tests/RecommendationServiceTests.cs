using System.Text.Json;
using BookTracker.Application.DTOs;
using BookTracker.Application.Interfaces;
using BookTracker.Application.Services;
using BookTracker.Domain.Entities;
using Moq;
using Xunit;

namespace BookTracker.Application.Tests;

public class RecommendationServiceTests
{
    private static readonly float[] UnitX = [1f, 0f];
    private static readonly float[] UnitY = [0f, 1f];
    private static readonly float[] SimilarToX = [0.8f, 0.2f];

    private readonly Mock<IBookRepository> _bookRepoMock = new();
    private readonly Mock<IAIService> _aiServiceMock = new();
    private readonly RecommendationService _sut;

    public RecommendationServiceTests()
    {
        _aiServiceMock.SetupGet(x => x.EmbeddingModelName).Returns("gemini-embedding-2");
        _sut = new RecommendationService(_bookRepoMock.Object, _aiServiceMock.Object);
    }

    [Fact]
    public async Task SyncEmbeddingsAsync_GeneratesOnlyForMissingOrOutdatedBooks()
    {
        var upToDateBook = new Book
        {
            Title = "Yabancı",
            Author = "Albert Camus",
            Genre = "Roman",
            EmbeddingJson = JsonSerializer.Serialize(UnitX),
            EmbeddingModel = "gemini-embedding-2"
        };
        var missingEmbeddingBook = new Book
        {
            Title = "Suç ve Ceza",
            Author = "Dostoyevski",
            Genre = "Roman",
            Description = "Vicdan ve adalet"
        };

        _bookRepoMock
            .Setup(r => r.GetAllTrackedAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([upToDateBook, missingEmbeddingBook]);
        _aiServiceMock
            .Setup(a => a.GenerateEmbeddingAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([0.5f, 0.5f]);

        var result = await _sut.SyncEmbeddingsAsync(forceRebuild: false);

        Assert.Equal(2, result.TotalBooks);
        Assert.Equal(1, result.UpdatedBooks);
        Assert.Equal(1, result.SkippedBooks);
        Assert.Equal("gemini-embedding-2", missingEmbeddingBook.EmbeddingModel);
        _bookRepoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RecommendAsync_ByQuery_RanksMostSimilarBookFirst()
    {
        var bookA = new Book
        {
            Title = "Kitap A",
            Author = "Yazar A",
            Genre = "Klasik",
            EmbeddingJson = JsonSerializer.Serialize(UnitX),
            EmbeddingModel = "gemini-embedding-2"
        };
        var bookB = new Book
        {
            Title = "Kitap B",
            Author = "Yazar B",
            Genre = "Bilim Kurgu",
            EmbeddingJson = JsonSerializer.Serialize(UnitY),
            EmbeddingModel = "gemini-embedding-2"
        };

        _bookRepoMock
            .Setup(r => r.GetAllTrackedAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([bookA, bookB]);
        _aiServiceMock
            .Setup(a => a.GenerateEmbeddingAsync(It.Is<string>(s => s.Contains("yalnızlık")), It.IsAny<CancellationToken>()))
            .ReturnsAsync([0.9f, 0.1f]);

        var response = await _sut.RecommendAsync(new RecommendBooksRequest(Query: "yalnızlık", TopK: 2));

        Assert.Equal("query", response.Mode);
        Assert.Equal(2, response.Recommendations.Count);
        Assert.Equal("Kitap A", response.Recommendations[0].Title);
        Assert.True(response.Recommendations[0].SimilarityScore > response.Recommendations[1].SimilarityScore);
    }

    [Fact]
    public async Task RecommendAsync_ByBookId_ExcludesSourceBookAndReturnsClosestMatch()
    {
        var sourceId = Guid.NewGuid();
        var sourceBook = new Book
        {
            Id = sourceId,
            Title = "Yabancı",
            Author = "Albert Camus",
            Genre = "Felsefi Roman",
            EmbeddingJson = JsonSerializer.Serialize(UnitX),
            EmbeddingModel = "gemini-embedding-2"
        };
        var similarBook = new Book
        {
            Title = "Dava",
            Author = "Franz Kafka",
            Genre = "Felsefi Roman",
            EmbeddingJson = JsonSerializer.Serialize(SimilarToX),
            EmbeddingModel = "gemini-embedding-2"
        };

        _bookRepoMock
            .Setup(r => r.GetAllTrackedAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([sourceBook, similarBook]);

        var response = await _sut.RecommendAsync(new RecommendBooksRequest(BookId: sourceId, TopK: 3));

        Assert.Equal("book", response.Mode);
        Assert.Equal(sourceId, response.SourceBookId);
        var recommended = Assert.Single(response.Recommendations);
        Assert.Equal("Dava", recommended.Title);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(25)]
    public async Task RecommendAsync_InvalidTopK_ThrowsArgumentException(int invalidTopK)
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _sut.RecommendAsync(new RecommendBooksRequest(Query: "roman", TopK: invalidTopK)));
    }

    [Fact]
    public async Task RecommendAsync_BothQueryAndBookIdProvided_ThrowsArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _sut.RecommendAsync(new RecommendBooksRequest(Query: "roman", BookId: Guid.NewGuid(), TopK: 3)));
    }

    [Fact]
    public async Task RecommendAsync_UnknownBookId_ThrowsKeyNotFoundException()
    {
        _bookRepoMock
            .Setup(r => r.GetAllTrackedAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _sut.RecommendAsync(new RecommendBooksRequest(BookId: Guid.NewGuid(), TopK: 3)));
    }
}
