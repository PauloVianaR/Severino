namespace Severino.Api.Contracts.Reviews;

public sealed record ProviderRatingResponse(
    ulong ProviderId,
    string ProviderName,
    decimal AverageRating,
    int TotalReviews);
