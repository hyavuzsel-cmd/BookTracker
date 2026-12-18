using BookTracker.Application.DTOs;

namespace BookTracker.Application.Interfaces;

public interface IRecommendationService
{
    Task<EmbeddingSyncResponse> SyncEmbeddingsAsync(
        bool forceRebuild = false,
        CancellationToken cancellationToken = default);

    Task<RecommendBooksResponse> RecommendAsync(
        RecommendBooksRequest request,
        CancellationToken cancellationToken = default);
}
