namespace Severino.Api.Contracts.Catalog;

public sealed record UpdateCategoryRequest(
    string Name,
    string? Description,
    string? Icon,
    bool IsActive,
    int SortOrder);
