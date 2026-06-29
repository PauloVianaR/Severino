namespace Severino.Api.Contracts.Search;

public sealed record ProviderSearchResult(
    ulong ProviderId,
    string FullName,
    string? AvatarUrl,
    decimal Rating,
    int TotalReviews,
    double DistanceKm,
    decimal? Price,
    List<ProviderServiceSearchItem> Services);

public sealed record ProviderServiceSearchItem(
    ulong ServiceId,
    string ServiceName,
    decimal? Price,
    decimal? RadiusKm);
