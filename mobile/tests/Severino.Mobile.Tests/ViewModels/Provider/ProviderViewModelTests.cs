using Refit;
using Severino.Mobile.Models;
using Severino.Mobile.Services;
using Severino.Mobile.Tests.Support;
using Severino.Mobile.ViewModels.Provider;

namespace Severino.Mobile.Tests.ViewModels.Provider;

public class ProviderViewModelTests
{
    [Fact]
    public async Task RegisterProvider_rejects_missing_required_fields()
    {
        var viewModel = new RegisterProviderViewModel(new FakeSeverinoApi(), new FakeTokenStorageService(), new FakeLocationCaptureService());

        await viewModel.RegisterCommand.ExecuteAsync(null);

        Assert.Equal("Nome, email e senha sao obrigatorios.", viewModel.ErrorMessage);
        Assert.False(viewModel.IsBusy);
    }

    [Fact]
    public async Task RegisterProvider_rejects_short_password()
    {
        var viewModel = new RegisterProviderViewModel(new FakeSeverinoApi(), new FakeTokenStorageService(), new FakeLocationCaptureService())
        {
            FullName = "Ana Souza",
            Email = "ana@email.com",
            Password = "1234"
        };

        await viewModel.RegisterCommand.ExecuteAsync(null);

        Assert.Equal("Senha deve ter no minimo 8 caracteres.", viewModel.ErrorMessage);
        Assert.False(viewModel.IsBusy);
    }

    [Fact]
    public async Task RegisterProvider_saves_tokens_when_api_returns_auth()
    {
        var api = new FakeSeverinoApi(registerProviderResponse: new FakeIApiResponse<AuthResponse>(new AuthResponse("access", "refresh", 3600, "Provider", 42, "Ana Souza")));
        var tokenStorage = new FakeTokenStorageService();
        var viewModel = new RegisterProviderViewModel(api, tokenStorage, new FakeLocationCaptureService())
        {
            FullName = "Ana Souza",
            Email = "ana@email.com",
            Password = "12345678",
            ServiceRadiusKm = 25,
            Street = "Rua A",
            City = "Sao Paulo",
            State = "SP",
            ZipCode = "01000-000"
        };

        await viewModel.RegisterCommand.ExecuteAsync(null);

        Assert.True(api.RegisterProviderCalled);
        Assert.Equal("access", tokenStorage.AccessToken);
        Assert.Equal("refresh", tokenStorage.RefreshToken);
        Assert.Equal("Provider", tokenStorage.Role);
        Assert.Equal("42", tokenStorage.UserId);
        Assert.Equal("homeProvider", tokenStorage.LastNavigation);
        Assert.False(viewModel.IsBusy);
        Assert.Equal(string.Empty, viewModel.ErrorMessage);
    }

    [Fact]
    public async Task HomeProvider_loads_summary_metrics()
    {
        var today = DateTime.UtcNow.Date;
        var api = new FakeSeverinoApi(
            profileResponse: new ProfileResponse(1, "Ana Souza", "ana@email.com", null, "Provider", "Active", null, null, null, null, null, null, null, null, 4.7m, 11, today),
            pendingOrders: new PagedResult<OrderResponse>(
                [new OrderResponse(1, "Servico A", "Ana", "Cliente", "pending", 100m, today)],
                1,
                1,
                10),
            inProgressOrders: new PagedResult<OrderResponse>(
                [new OrderResponse(2, "Servico B", "Ana", "Cliente", "in_progress", 150m, today)],
                1,
                1,
                10));

        var viewModel = new HomeProviderViewModel(api);

        await WaitForAsync(() => viewModel.IsBusy == false);

        Assert.Equal("Ola, Ana Souza", viewModel.Greeting);
        Assert.Equal(1, viewModel.NewOrdersCount);
        Assert.Single(viewModel.RecentOrders);
        Assert.Equal(1, viewModel.TodayOrdersCount);
        Assert.Equal(100m, viewModel.TodayRevenue);
    }

    [Fact]
    public async Task MyOrdersProvider_groups_orders_by_status()
    {
        var api = new FakeSeverinoApi(
            orders: new PagedResult<OrderResponse>(
                [
                    new OrderResponse(1, "A", null, null, "pending", 10m, DateTime.UtcNow),
                    new OrderResponse(2, "B", null, null, "accepted", 20m, DateTime.UtcNow),
                    new OrderResponse(3, "C", null, null, "in_progress", 30m, DateTime.UtcNow),
                    new OrderResponse(4, "D", null, null, "confirmed", 40m, DateTime.UtcNow)
                ],
                4,
                1,
                10));

        var viewModel = new MyOrdersProviderViewModel(api);
        await viewModel.LoadCommand.ExecuteAsync(null);

        Assert.Equal(1, viewModel.NewOrders.Count);
        Assert.Equal(1, viewModel.AcceptedOrders.Count);
        Assert.Equal(1, viewModel.InProgressOrders.Count);
        Assert.Equal(1, viewModel.CompletedOrders.Count);
    }

    [Fact]
    public async Task AddServiceViewModel_loads_categories_and_services()
    {
        var api = new FakeSeverinoApi(
            categories: [new CategoryResponse(1, "Limpeza", "limpeza", null, "broom", true, 1)],
            services: new PagedResult<ServiceResponse>(
                [new ServiceResponse(5, 1, "Limpeza", "Faxina", null, 100m, true)],
                1,
                1,
                10));

        var viewModel = new AddServiceViewModel(api);
        await viewModel.LoadCommand.ExecuteAsync(null);
        viewModel.SelectedCategory = new CategoryResponse(1, "Limpeza", "limpeza", null, "broom", true, 1);

        await WaitForAsync(() => viewModel.IsBusy == false && viewModel.Services.Count == 1);

        Assert.Single(viewModel.Categories);
        Assert.Single(viewModel.Services);
        Assert.Null(viewModel.SelectedService);
    }

    [Fact]
    public async Task ProfileProvider_loads_profile_and_clears_tokens_on_logout()
    {
        var api = new FakeSeverinoApi(profileResponse: new ProfileResponse(1, "Ana Souza", "ana@email.com", "11999999999", "Provider", "Active", null, null, null, "Desc", null, null, null, null, 4.8m, 9, DateTime.UtcNow));
        var tokenStorage = new FakeTokenStorageService(accessToken: "access-token", refreshToken: "refresh-token");
        var viewModel = new ProfileProviderViewModel(api, tokenStorage, new FakeLocationCaptureService());

        await viewModel.AppearCommand.ExecuteAsync(null);
        await viewModel.LogoutCommand.ExecuteAsync(null);

        Assert.Equal("Ana Souza", viewModel.FullName);
        Assert.Equal("ana@email.com", viewModel.Email);
        Assert.True(tokenStorage.ClearCalled);
        Assert.Null(tokenStorage.LastNavigation);
    }

    [Fact]
    public async Task OrderDetailProvider_loads_order_when_order_id_changes()
    {
        var api = new FakeSeverinoApi(
            orderDetailResponse: new OrderDetailResponse(7, "Servico", "Ana", "Cliente", "11999999999", "11888888888", "pending", 50m, null, null, null, DateTime.UtcNow, DateTime.UtcNow, null));

        var viewModel = new OrderDetailProviderViewModel(api) { OrderId = 7 };

        await WaitForAsync(() => viewModel.IsBusy == false && viewModel.Order is not null);

        Assert.NotNull(viewModel.Order);
        Assert.Equal(7u, viewModel.OrderId);
    }

    private static async Task WaitForAsync(Func<bool> predicate, int timeoutMs = 3000)
    {
        var start = DateTime.UtcNow;
        while (!predicate())
        {
            if ((DateTime.UtcNow - start).TotalMilliseconds > timeoutMs)
            {
                throw new TimeoutException("Timed out waiting for view model initialization.");
            }

            await Task.Delay(25);
        }
    }

    private sealed class FakeTokenStorageService : ITokenStorageService
    {
        private readonly string? _accessToken;
        private readonly string? _refreshToken;

        public FakeTokenStorageService(string? accessToken = null, string? refreshToken = null)
        {
            _accessToken = accessToken;
            _refreshToken = refreshToken;
        }

        public string? AccessToken { get; private set; }
        public string? RefreshToken { get; private set; }
        public string? Role { get; private set; }
        public string? UserId { get; private set; }
        public bool ClearCalled { get; private set; }
        public string? LastNavigation { get; private set; }

        public Task<string?> GetAccessTokenAsync() => Task.FromResult(_accessToken);
        public Task<string?> GetRefreshTokenAsync() => Task.FromResult(_refreshToken);
        public Task<string?> GetRoleAsync() => Task.FromResult<string?>(null);
        public Task<string?> GetUserIdAsync() => Task.FromResult<string?>(null);
        public Task SaveTokensAsync(string accessToken, string refreshToken, string role, string usuarioId)
        {
            AccessToken = accessToken;
            RefreshToken = refreshToken;
            Role = role;
            UserId = usuarioId;
            LastNavigation = "homeProvider";
            return Task.CompletedTask;
        }
        public Task ClearAsync()
        {
            ClearCalled = true;
            return Task.CompletedTask;
        }
    }

    private sealed class FakeLocationCaptureService : ILocationCaptureService
    {
        public Task<(decimal? Latitude, decimal? Longitude, string? ErrorMessage)> CaptureCurrentLocationAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<(decimal? Latitude, decimal? Longitude, string? ErrorMessage)>((null, null, "Sem GPS"));
    }

    private sealed class FakeSeverinoApi : ISeverinoApi
    {
        private readonly IApiResponse<AuthResponse>? _registerProviderResponse;
        private readonly ProfileResponse? _profileResponse;
        private readonly PagedResult<OrderResponse>? _orders;
        private readonly PagedResult<CategoryResponse>? _categories;
        private readonly PagedResult<ServiceResponse>? _services;
        private readonly OrderDetailResponse? _orderDetailResponse;

        public bool RegisterProviderCalled { get; private set; }

        public FakeSeverinoApi(IApiResponse<AuthResponse>? registerProviderResponse = null, ProfileResponse? profileResponse = null, PagedResult<OrderResponse>? pendingOrders = null, PagedResult<OrderResponse>? inProgressOrders = null, PagedResult<OrderResponse>? orders = null, List<CategoryResponse>? categories = null, PagedResult<ServiceResponse>? services = null, OrderDetailResponse? orderDetailResponse = null)
        {
            _registerProviderResponse = registerProviderResponse;
            _profileResponse = profileResponse;
            _orders = orders ?? pendingOrders ?? inProgressOrders;
            _categories = categories is null ? null : new PagedResult<CategoryResponse>(categories, 1, categories.Count, 10);
            _services = services;
            _orderDetailResponse = orderDetailResponse;
        }

        public Task<IApiResponse<object>> GetHealthAsync() => throw new NotImplementedException();
        public Task<IApiResponse<AuthResponse>> RegisterClientAsync(RegisterClientRequest request) => throw new NotImplementedException();
        public Task<IApiResponse<AuthResponse>> RegisterProviderAsync(RegisterProviderRequest request)
        {
            RegisterProviderCalled = true;
            return Task.FromResult(_registerProviderResponse ?? new FakeIApiResponse<AuthResponse>(null));
        }
        public Task<IApiResponse<AuthResponse>> LoginAsync(LoginRequest request) => throw new NotImplementedException();
        public Task<IApiResponse<AuthResponse>> RefreshAsync(RefreshRequest request) => throw new NotImplementedException();
        public Task<IApiResponse<object>> LogoutAsync(RefreshRequest request) => Task.FromResult<IApiResponse<object>>(new FakeIApiResponse<object>(null));
        public Task<IApiResponse<MeResponse>> GetMeAsync() => throw new NotImplementedException();
        public Task<IApiResponse<List<CategoryResponse>>> GetCategoriesAsync() => Task.FromResult<IApiResponse<List<CategoryResponse>>>(new FakeIApiResponse<List<CategoryResponse>>(_categories?.Items ?? []));
        public Task<IApiResponse<CategoryDetailResponse>> GetCategoryAsync(long id) => throw new NotImplementedException();
        public Task<IApiResponse<PagedResult<ServiceResponse>>> GetServicesAsync(long? categoryId, string? search, int page, int pageSize) => Task.FromResult<IApiResponse<PagedResult<ServiceResponse>>>(new FakeIApiResponse<PagedResult<ServiceResponse>>(_services));
        public Task<IApiResponse<ServiceResponse>> GetServiceAsync(long id) => throw new NotImplementedException();
        public Task<IApiResponse<List<ProviderServiceResponse>>> GetMyProviderServicesAsync() => throw new NotImplementedException();
        public Task<IApiResponse<ProviderServiceResponse>> AddMyProviderServiceAsync(AddProviderServiceRequest request) => throw new NotImplementedException();
        public Task<IApiResponse<ProviderServiceResponse>> UpdateMyProviderServiceAsync(long id, UpdateProviderServiceRequest request) => throw new NotImplementedException();
        public Task<IApiResponse<object>> DeleteMyProviderServiceAsync(long id) => throw new NotImplementedException();
        public Task<IApiResponse<PagedResult<OrderResponse>>> GetOrdersAsync(string? status, int page, int pageSize) => Task.FromResult<IApiResponse<PagedResult<OrderResponse>>>(new FakeIApiResponse<PagedResult<OrderResponse>>(_orders));
        public Task<IApiResponse<OrderDetailResponse>> GetOrderAsync(long id) => Task.FromResult<IApiResponse<OrderDetailResponse>>(new FakeIApiResponse<OrderDetailResponse>(_orderDetailResponse));
        public Task<IApiResponse<OrderResponse>> CreateOrderAsync(CreateOrderRequest request) => throw new NotImplementedException();
        public Task<IApiResponse<OrderResponse>> AcceptOrderAsync(long id) => throw new NotImplementedException();
        public Task<IApiResponse<OrderResponse>> RejectOrderAsync(long id, RejectOrderRequest? request) => throw new NotImplementedException();
        public Task<IApiResponse<OrderResponse>> StartOrderAsync(long id) => throw new NotImplementedException();
        public Task<IApiResponse<OrderResponse>> CompleteOrderAsync(long id) => throw new NotImplementedException();
        public Task<IApiResponse<OrderResponse>> ConfirmOrderAsync(long id) => throw new NotImplementedException();
        public Task<IApiResponse<object>> OpenOrderDisputeAsync(long id, OpenDisputeRequest request) => throw new NotImplementedException();
        public Task<IApiResponse<ProfileResponse>> GetProfileAsync() => Task.FromResult<IApiResponse<ProfileResponse>>(new FakeIApiResponse<ProfileResponse>(_profileResponse));
        public Task<IApiResponse<ProfileResponse>> UpdateProfileAsync(UpdateProfileRequest request) => throw new NotImplementedException();
        public Task<IApiResponse<object>> ChangePasswordAsync(ChangePasswordRequest request) => throw new NotImplementedException();
        public Task<IApiResponse<List<PaymentResponse>>> GetPaymentsAsync() => throw new NotImplementedException();
        public Task<IApiResponse<PaymentResponse>> GetPaymentAsync(long id) => throw new NotImplementedException();
        public Task<IApiResponse<PaymentResponse>> CreatePaymentAsync(CreatePaymentRequest request) => throw new NotImplementedException();
        public Task<IApiResponse<PaymentStatusResponse>> GetPaymentStatusAsync(long id) => throw new NotImplementedException();
        public Task<IApiResponse<List<NotificationResponse>>> GetNotificationsAsync() => throw new NotImplementedException();
        public Task<IApiResponse<UnreadCountResponse>> GetUnreadCountAsync() => throw new NotImplementedException();
        public Task<IApiResponse<object>> MarkNotificationReadAsync(long id) => throw new NotImplementedException();
        public Task<IApiResponse<object>> MarkAllNotificationsReadAsync() => throw new NotImplementedException();
        public Task<IApiResponse<ReviewResponse>> CreateReviewAsync(CreateReviewRequest request) => throw new NotImplementedException();
        public Task<IApiResponse<PagedResult<ProviderSearchResult>>> SearchServicesAsync(long? categoryId, long? serviceId, decimal lat, decimal lng, decimal? maxDistance, decimal? minPrice, decimal? maxPrice, decimal? minRating, int page, int pageSize) => throw new NotImplementedException();
        public Task<IApiResponse<PagedResult<ProviderSearchResult>>> SearchNearbyAsync(long? categoryId, long? serviceId, decimal? maxDistance, decimal? minPrice, decimal? maxPrice, decimal? minRating, int page, int pageSize) => throw new NotImplementedException();
        public Task<IApiResponse<ProviderDetailResponse>> GetProviderDetailAsync(long id, decimal? lat, decimal? lng) => throw new NotImplementedException();
    }
}
