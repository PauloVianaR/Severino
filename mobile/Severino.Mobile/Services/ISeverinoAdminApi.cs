using Refit;
using Severino.Mobile.Models;

namespace Severino.Mobile.Services;

public interface ISeverinoAdminApi
{
    [Get("/api/admin/configs")]
    Task<ApiResponse<List<ConfigItemDto>>> GetConfigsAsync();

    [Get("/api/admin/configs/{key}")]
    Task<ApiResponse<ConfigItemDto>> GetConfigAsync(string key);

    [Put("/api/admin/configs/{key}")]
    Task<ApiResponse<object>> UpdateConfigAsync(string key, [Body] UpdateConfigDto body);

    [Get("/api/admin/categories")]
    Task<ApiResponse<List<CategoryResponse>>> GetCategoriesAsync();

    [Post("/api/admin/categories")]
    Task<ApiResponse<CategoryResponse>> CreateCategoryAsync([Body] CreateCategoryRequest request);

    [Put("/api/admin/categories/{id}")]
    Task<ApiResponse<CategoryResponse>> UpdateCategoryAsync(long id, [Body] UpdateCategoryRequest request);

    [Delete("/api/admin/categories/{id}")]
    Task<ApiResponse<object>> DeleteCategoryAsync(long id);

    [Get("/api/admin/services")]
    Task<ApiResponse<PagedResult<ServiceResponse>>> GetServicesAsync([Query] long? categoryId, [Query] int page, [Query] int pageSize);

    [Post("/api/admin/services")]
    Task<ApiResponse<ServiceResponse>> CreateServiceAsync([Body] CreateServiceRequest request);

    [Put("/api/admin/services/{id}")]
    Task<ApiResponse<ServiceResponse>> UpdateServiceAsync(long id, [Body] UpdateServiceRequest request);

    [Delete("/api/admin/services/{id}")]
    Task<ApiResponse<object>> DeleteServiceAsync(long id);
}

public class ConfigItemDto
{
    public int Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Type { get; set; } = "string";
    public string? Description { get; set; }
    public bool IsEditable { get; set; }
}

public class UpdateConfigDto
{
    public string Value { get; set; } = string.Empty;
}

public class CreateCategoryRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Icon { get; set; }
    public int SortOrder { get; set; }
}

public class UpdateCategoryRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Icon { get; set; }
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }
}

public class CreateServiceRequest
{
    public ulong CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal? BasePrice { get; set; }
}

public class UpdateServiceRequest
{
    public ulong CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal? BasePrice { get; set; }
    public bool IsActive { get; set; }
}
