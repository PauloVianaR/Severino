namespace Severino.Api.Contracts.Catalog;

public sealed record CategoryDto(
    ulong Id,
    string Name,
    string Slug,
    string? Description,
    string? Icon,
    bool IsActive,
    int SortOrder);
