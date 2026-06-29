using System.Text.Json.Serialization;

namespace Severino.Mobile.Models;

public sealed record CategoryResponse(
    [property: JsonPropertyName("id")] ulong Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("slug")] string Slug,
    [property: JsonPropertyName("description")] string? Description,
    [property: JsonPropertyName("icon")] string? Icon,
    [property: JsonPropertyName("isActive")] bool IsActive,
    [property: JsonPropertyName("sortOrder")] int SortOrder);

public sealed record CategoryDetailResponse(
    [property: JsonPropertyName("id")] ulong Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("slug")] string Slug,
    [property: JsonPropertyName("description")] string? Description,
    [property: JsonPropertyName("icon")] string? Icon,
    [property: JsonPropertyName("sortOrder")] int SortOrder,
    [property: JsonPropertyName("services")] List<ServiceResponse>? Services);

public sealed record ServiceResponse(
    [property: JsonPropertyName("id")] ulong Id,
    [property: JsonPropertyName("categoryId")] ulong CategoryId,
    [property: JsonPropertyName("categoryName")] string CategoryName,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("description")] string? Description,
    [property: JsonPropertyName("basePrice")] decimal? BasePrice,
    [property: JsonPropertyName("isActive")] bool IsActive);

public sealed record ProviderServiceResponse(
    [property: JsonPropertyName("id")] ulong Id,
    [property: JsonPropertyName("providerId")] ulong ProviderId,
    [property: JsonPropertyName("serviceId")] ulong ServiceId,
    [property: JsonPropertyName("serviceName")] string ServiceName,
    [property: JsonPropertyName("description")] string? Description,
    [property: JsonPropertyName("customPrice")] decimal? CustomPrice,
    [property: JsonPropertyName("customRadiusKm")] decimal? CustomRadiusKm,
    [property: JsonPropertyName("isActive")] bool IsActive);

public sealed record AddProviderServiceRequest(
    [property: JsonPropertyName("serviceId")] ulong ServiceId,
    [property: JsonPropertyName("customPrice")] decimal? CustomPrice,
    [property: JsonPropertyName("customRadiusKm")] decimal? CustomRadiusKm);

public sealed record UpdateProviderServiceRequest(
    [property: JsonPropertyName("customPrice")] decimal? CustomPrice,
    [property: JsonPropertyName("customRadiusKm")] decimal? CustomRadiusKm,
    [property: JsonPropertyName("isActive")] bool IsActive);

public sealed record PagedResult<T>(
    [property: JsonPropertyName("items")] List<T> Items,
    [property: JsonPropertyName("totalCount")] int TotalCount,
    [property: JsonPropertyName("page")] int Page,
    [property: JsonPropertyName("pageSize")] int PageSize);
