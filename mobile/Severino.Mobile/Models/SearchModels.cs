using System.Text.Json.Serialization;

namespace Severino.Mobile.Models;

public sealed record ProviderSearchResult(
    [property: JsonPropertyName("providerId")] ulong ProviderId,
    [property: JsonPropertyName("fullName")] string FullName,
    [property: JsonPropertyName("avatarUrl")] string? AvatarUrl,
    [property: JsonPropertyName("rating")] decimal Rating,
    [property: JsonPropertyName("totalReviews")] int TotalReviews,
    [property: JsonPropertyName("distanceKm")] double DistanceKm,
    [property: JsonPropertyName("price")] decimal? Price,
    [property: JsonPropertyName("services")] List<ProviderServiceSearchItem>? Services);

public sealed record ProviderServiceSearchItem(
    [property: JsonPropertyName("serviceId")] ulong ServiceId,
    [property: JsonPropertyName("serviceName")] string ServiceName,
    [property: JsonPropertyName("price")] decimal? Price,
    [property: JsonPropertyName("radiusKm")] decimal? RadiusKm);

public sealed record ProviderDetailResponse(
    [property: JsonPropertyName("providerId")] ulong ProviderId,
    [property: JsonPropertyName("fullName")] string FullName,
    [property: JsonPropertyName("avatarUrl")] string? AvatarUrl,
    [property: JsonPropertyName("description")] string? Description,
    [property: JsonPropertyName("rating")] decimal Rating,
    [property: JsonPropertyName("totalReviews")] int TotalReviews,
    [property: JsonPropertyName("distanceKm")] double? DistanceKm,
    [property: JsonPropertyName("services")] List<ProviderServiceDetailItem>? Services,
    [property: JsonPropertyName("reviews")] List<ProviderReviewItem>? Reviews);

public sealed record ProviderServiceDetailItem(
    [property: JsonPropertyName("serviceId")] ulong ServiceId,
    [property: JsonPropertyName("serviceName")] string ServiceName,
    [property: JsonPropertyName("description")] string? Description,
    [property: JsonPropertyName("price")] decimal? Price,
    [property: JsonPropertyName("radiusKm")] decimal? RadiusKm);

public sealed record ProviderReviewItem(
    [property: JsonPropertyName("reviewId")] ulong ReviewId,
    [property: JsonPropertyName("clientName")] string ClientName,
    [property: JsonPropertyName("rating")] byte Rating,
    [property: JsonPropertyName("comment")] string? Comment,
    [property: JsonPropertyName("createdAt")] DateTime CreatedAt);
