namespace Severino.Api.Contracts.Search;

public sealed record ProviderDetailResponse(
    ulong ProviderId,
    string FullName,
    string? AvatarUrl,
    string? Description,
    decimal Rating,
    int TotalReviews,
    double? DistanceKm,
    List<ProviderServiceDetailItem> Services,
    List<ProviderReviewItem> Reviews);

public sealed record ProviderServiceDetailItem(
    ulong ServiceId,
    string ServiceName,
    string? Description,
    decimal? Price,
    decimal? RadiusKm);

public sealed record ProviderReviewItem(
    ulong ReviewId,
    string ClientName,
    byte Rating,
    string? Comment,
    DateTime CreatedAt);
