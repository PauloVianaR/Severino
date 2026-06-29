using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Severino.AdminWeb.Services;

public class ConfigDto
{
    public int Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Type { get; set; } = "string";
    public string? Description { get; set; }
    public bool IsEditable { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class AdminApiService
{
    private readonly HttpClient _httpClient;
    private readonly SeverinoAuthStateProvider _authProvider;

    public AdminApiService(HttpClient httpClient, SeverinoAuthStateProvider authProvider)
    {
        _httpClient = httpClient;
        _authProvider = authProvider;
    }

    private async Task SetAuthHeaderAsync()
    {
        var token = await _authProvider.GetAccessTokenAsync();
        if (!string.IsNullOrEmpty(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }

    public async Task<AuthResponse?> LoginAsync(string email, string password)
    {
        var response = await _httpClient.PostAsJsonAsync("api/auth/login", new { email, password });
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<AuthResponse>();
        }
        return null;
    }

    public async Task<List<ConfigDto>> GetConfigsAsync()
    {
        await SetAuthHeaderAsync();
        var response = await _httpClient.GetFromJsonAsync<List<ConfigDto>>("api/admin/configs");
        return response ?? new();
    }

    public async Task<ConfigDto?> GetConfigAsync(string key)
    {
        await SetAuthHeaderAsync();
        return await _httpClient.GetFromJsonAsync<ConfigDto>($"api/admin/configs/{key}");
    }

    public async Task<bool> UpdateConfigAsync(string key, string value)
    {
        await SetAuthHeaderAsync();
        var response = await _httpClient.PutAsJsonAsync($"api/admin/configs/{key}", new { value });
        return response.IsSuccessStatusCode;
    }

    public async Task<List<CategoryDto>> GetCategoriesAsync()
    {
        await SetAuthHeaderAsync();
        var response = await _httpClient.GetFromJsonAsync<List<CategoryDto>>("api/admin/categories");
        return response ?? new();
    }

    public async Task<CategoryDto?> CreateCategoryAsync(CreateCategoryRequest request)
    {
        await SetAuthHeaderAsync();
        var response = await _httpClient.PostAsJsonAsync("api/admin/categories", request);
        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<CategoryDto>();
        return null;
    }

    public async Task<CategoryDto?> UpdateCategoryAsync(ulong id, UpdateCategoryRequest request)
    {
        await SetAuthHeaderAsync();
        var response = await _httpClient.PutAsJsonAsync($"api/admin/categories/{id}", request);
        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<CategoryDto>();
        return null;
    }

    public async Task<bool> DeleteCategoryAsync(ulong id)
    {
        await SetAuthHeaderAsync();
        var response = await _httpClient.DeleteAsync($"api/admin/categories/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<int> CountServicesByCategoryAsync(ulong categoryId)
    {
        await SetAuthHeaderAsync();
        var response = await _httpClient.GetFromJsonAsync<PagedResult<ServiceDto>>($"api/admin/services?categoryId={categoryId}&page=1&pageSize=1");
        return response?.TotalCount ?? 0;
    }

    public async Task<PagedResult<ServiceDto>> GetServicesAsync(ulong? categoryId, int page = 1, int pageSize = 20)
    {
        await SetAuthHeaderAsync();
        var url = $"api/admin/services?page={page}&pageSize={pageSize}";
        if (categoryId.HasValue) url += $"&categoryId={categoryId.Value}";
        var response = await _httpClient.GetFromJsonAsync<PagedResult<ServiceDto>>(url);
        return response ?? new();
    }

    public async Task<ServiceDto?> CreateServiceAsync(CreateServiceRequest request)
    {
        await SetAuthHeaderAsync();
        var response = await _httpClient.PostAsJsonAsync("api/admin/services", request);
        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<ServiceDto>();
        return null;
    }

    public async Task<ServiceDto?> UpdateServiceAsync(ulong id, UpdateServiceRequest request)
    {
        await SetAuthHeaderAsync();
        var response = await _httpClient.PutAsJsonAsync($"api/admin/services/{id}", request);
        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<ServiceDto>();
        return null;
    }

    public async Task<bool> DeleteServiceAsync(ulong id)
    {
        await SetAuthHeaderAsync();
        var response = await _httpClient.DeleteAsync($"api/admin/services/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<PagedResult<UserDto>> GetUsersAsync(string? search = null, string? role = null, bool? isActive = null, int page = 1, int pageSize = 20)
    {
        await SetAuthHeaderAsync();
        var query = new System.Collections.Generic.List<string>();
        if (!string.IsNullOrEmpty(search)) query.Add($"search={Uri.EscapeDataString(search)}");
        if (!string.IsNullOrEmpty(role)) query.Add($"role={Uri.EscapeDataString(role)}");
        if (isActive.HasValue) query.Add($"isActive={isActive.Value.ToString().ToLowerInvariant()}");
        query.Add($"page={page}");
        query.Add($"pageSize={pageSize}");
        var url = "api/admin/users?" + string.Join("&", query);
        var response = await _httpClient.GetFromJsonAsync<PagedResult<UserDto>>(url);
        return response ?? new();
    }

    public async Task ToggleUserBanAsync(ulong id)
    {
        await SetAuthHeaderAsync();
        await _httpClient.PutAsync($"api/admin/users/{id}/ban", null);
    }

    public async Task<PagedResult<DisputeDto>> GetDisputesAsync(string? status = null, int page = 1, int pageSize = 20)
    {
        await SetAuthHeaderAsync();
        var query = new System.Collections.Generic.List<string>();
        if (!string.IsNullOrEmpty(status)) query.Add($"status={Uri.EscapeDataString(status)}");
        query.Add($"page={page}");
        query.Add($"pageSize={pageSize}");
        var url = "api/admin/disputes?" + string.Join("&", query);
        var response = await _httpClient.GetFromJsonAsync<PagedResult<DisputeDto>>(url);
        return response ?? new();
    }

    public async Task<bool> ResolveDisputeAsync(ulong id, string winner)
    {
        await SetAuthHeaderAsync();
        var response = await _httpClient.PostAsJsonAsync($"api/admin/disputes/{id}/resolve", new { winner });
        return response.IsSuccessStatusCode;
    }

    public async Task<DashboardStats> GetDashboardStatsAsync()
    {
        await SetAuthHeaderAsync();

        var usersStatsTask = _httpClient.GetFromJsonAsync<UserStatsResponse>("api/admin/users/stats");
        var ordersStatsTask = _httpClient.GetFromJsonAsync<OrderStatsResponse>("api/admin/orders/stats");
        var recentOrdersTask = _httpClient.GetFromJsonAsync<PagedResult<RecentOrderDto>>("api/admin/orders?page=1&pageSize=5");
        var openDisputesTask = _httpClient.GetFromJsonAsync<PagedResult<DisputeDto>>("api/admin/disputes?status=OPEN&page=1&pageSize=1");

        var usersStats = await usersStatsTask ?? new();
        var ordersStats = await ordersStatsTask ?? new();
        var recentOrders = await recentOrdersTask ?? new();
        var openDisputes = await openDisputesTask ?? new();

        var today = DateTime.UtcNow.Date;
        var todayRevenue = ordersStats.DailyRevenue?
            .FirstOrDefault(d => d.Date.Date == today)?.Revenue ?? 0m;

        var chartData = ordersStats.DailyRevenue?
            .OrderBy(d => d.Date)
            .TakeLast(7)
            .Select(d => d.Revenue)
            .ToList() ?? new();

        if (chartData.Count < 7)
        {
            while (chartData.Count < 7) chartData.Insert(0, 0m);
        }

        return new DashboardStats
        {
            TotalUsers = usersStats.TotalUsers,
            OrdersToday = ordersStats.DailyRevenue?.Any(d => d.Date.Date == today && d.Revenue > 0) == true ? ordersStats.Total : 0,
            RevenueToday = todayRevenue,
            OpenDisputes = openDisputes.TotalCount,
            ChartData = chartData,
            RecentOrders = recentOrders.Items ?? new()
        };
    }

    public async Task<PagedResult<RecentOrderDto>> GetOrdersAsync(int page = 1, int pageSize = 20)
    {
        await SetAuthHeaderAsync();
        var response = await _httpClient.GetFromJsonAsync<PagedResult<RecentOrderDto>>($"api/admin/orders?page={page}&pageSize={pageSize}");
        return response ?? new();
    }

    private class UserStatsResponse
    {
        public int TotalUsers { get; set; }
        public int TotalClients { get; set; }
        public int TotalProviders { get; set; }
        public int TotalAdmins { get; set; }
    }

    private class OrderStatsResponse
    {
        public int Total { get; set; }
        public int Pending { get; set; }
        public int Accepted { get; set; }
        public int InProgress { get; set; }
        public int Completed { get; set; }
        public int Cancelled { get; set; }
        public decimal Revenue { get; set; }
        public List<DailyRevenueDto>? DailyRevenue { get; set; }
    }

    private class DailyRevenueDto
    {
        public DateTime Date { get; set; }
        public decimal Revenue { get; set; }
    }
}
