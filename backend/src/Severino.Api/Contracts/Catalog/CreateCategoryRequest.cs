namespace Severino.Api.Contracts.Catalog;

public sealed record CreateCategoryRequest(
    string Name,
    string? Description,
    string? Icon,
    int SortOrder);
