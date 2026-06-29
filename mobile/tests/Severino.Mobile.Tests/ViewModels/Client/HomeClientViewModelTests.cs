using Refit;
using Severino.Mobile.Models;
using Severino.Mobile.Services;
using Severino.Mobile.Tests.Support;
using Severino.Mobile.ViewModels.Client;

namespace Severino.Mobile.Tests.ViewModels.Client;

public class HomeClientViewModelTests
{
    [Fact]
    public async Task Constructor_loads_data_and_updates_properties()
    {
        var api = new FakeSeverinoApi(
            new MeResponse(1, "Maria Silva", "maria@email.com", null, "Client", "Active", DateTime.UtcNow),
            [new CategoryResponse(10, "Limpeza", "limpeza", null, "broom", true, 1)],
            new PagedResult<ProviderSearchResult>(
                [new ProviderSearchResult(99, "Ana", null, 4.8m, 23, 1.5, 150m, null)],
                1,
                1,
                10));

        var viewModel = new HomeClientViewModel(api, new FakeTokenStorageService());

        await WaitForAsync(() => viewModel.IsBusy == false);

        Assert.Equal("Ola, Maria Silva", viewModel.Greeting);
        Assert.Single(viewModel.Categories);
        Assert.Single(viewModel.TopProviders);
        Assert.False(viewModel.IsBusy);
        Assert.Equal(1, api.GetMeCalls);
        Assert.Equal(1, api.GetCategoriesCalls);
        Assert.Equal(1, api.SearchNearbyCalls);
    }

    [Fact]
    public async Task Constructor_keeps_defaults_when_api_fails()
    {
        var api = new FakeSeverinoApi(throwOnLoad: true);

        var viewModel = new HomeClientViewModel(api, new FakeTokenStorageService());

        await WaitForAsync(() => viewModel.IsBusy == false);

        Assert.Equal("Ola", viewModel.Greeting);
        Assert.Empty(viewModel.Categories);
        Assert.Empty(viewModel.TopProviders);
        Assert.False(viewModel.IsBusy);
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
        public Task<string?> GetAccessTokenAsync() => Task.FromResult<string?>(null);
        public Task<string?> GetRefreshTokenAsync() => Task.FromResult<string?>(null);
        public Task<string?> GetRoleAsync() => Task.FromResult<string?>(null);
        public Task<string?> GetUserIdAsync() => Task.FromResult<string?>(null);
        public Task SaveTokensAsync(string accessToken, string refreshToken, string role, string usuarioId) => Task.CompletedTask;
        public Task ClearAsync() => Task.CompletedTask;
    }

    private sealed class FakeSeverinoApi : ISeverinoApi
    {
        private readonly MeResponse? _meResponse;
        private readonly List<CategoryResponse>? _categories;
        private readonly PagedResult<ProviderSearchResult>? _nearby;
        private readonly bool _throwOnLoad;

        public int GetMeCalls { get; private set; }
        public int GetCategoriesCalls { get; private set; }
        public int SearchNearbyCalls { get; private set; }

        public FakeSeverinoApi(MeResponse? meResponse = null, List<CategoryResponse>? categories = null, PagedResult<ProviderSearchResult>? nearby = null, bool throwOnLoad = false)
        {
            _meResponse = meResponse;
            _categories = categories;
            _nearby = nearby;
            _throwOnLoad = throwOnLoad;
        }

        public Task<IApiResponse<object>> GetHealthAsync() => throw new NotImplementedException();
        public Task<IApiResponse<AuthResponse>> RegisterClientAsync(RegisterClientRequest request) => throw new NotImplementedException();
        public Task<IApiResponse<AuthResponse>> RegisterProviderAsync(RegisterProviderRequest request) => throw new NotImplementedException();
        public Task<IApiResponse<AuthResponse>> LoginAsync(LoginRequest request) => throw new NotImplementedException();
        public Task<IApiResponse<AuthResponse>> RefreshAsync(RefreshRequest request) => throw new NotImplementedException();
        public Task<IApiResponse<object>> LogoutAsync(RefreshRequest request) => throw new NotImplementedException();
        public Task<IApiResponse<MeResponse>> GetMeAsync()
        {
            GetMeCalls++;
            if (_throwOnLoad) throw new InvalidOperationException("boom");
            return Task.FromResult<IApiResponse<MeResponse>>(new FakeIApiResponse<MeResponse>(_meResponse));
        }
        public Task<IApiResponse<List<CategoryResponse>>> GetCategoriesAsync()
        {
            GetCategoriesCalls++;
            if (_throwOnLoad) throw new InvalidOperationException("boom");
            return Task.FromResult<IApiResponse<List<CategoryResponse>>>(new FakeIApiResponse<List<CategoryResponse>>(_categories));
        }
        public Task<IApiResponse<CategoryDetailResponse>> GetCategoryAsync(long id) => throw new NotImplementedException();
        public Task<IApiResponse<PagedResult<ServiceResponse>>> GetServicesAsync(long? categoryId, string? search, int page, int pageSize) => throw new NotImplementedException();
        public Task<IApiResponse<ServiceResponse>> GetServiceAsync(long id) => throw new NotImplementedException();
        public Task<IApiResponse<List<ProviderServiceResponse>>> GetMyProviderServicesAsync() => throw new NotImplementedException();
        public Task<IApiResponse<ProviderServiceResponse>> AddMyProviderServiceAsync(AddProviderServiceRequest request) => throw new NotImplementedException();
        public Task<IApiResponse<ProviderServiceResponse>> UpdateMyProviderServiceAsync(long id, UpdateProviderServiceRequest request) => throw new NotImplementedException();
        public Task<IApiResponse<object>> DeleteMyProviderServiceAsync(long id) => throw new NotImplementedException();
        public Task<IApiResponse<PagedResult<OrderResponse>>> GetOrdersAsync(string? status, int page, int pageSize) => throw new NotImplementedException();
        public Task<IApiResponse<OrderDetailResponse>> GetOrderAsync(long id) => throw new NotImplementedException();
        public Task<IApiResponse<OrderResponse>> CreateOrderAsync(CreateOrderRequest request) => throw new NotImplementedException();
        public Task<IApiResponse<OrderResponse>> AcceptOrderAsync(long id) => throw new NotImplementedException();
        public Task<IApiResponse<OrderResponse>> RejectOrderAsync(long id, RejectOrderRequest? request) => throw new NotImplementedException();
        public Task<IApiResponse<OrderResponse>> StartOrderAsync(long id) => throw new NotImplementedException();
        public Task<IApiResponse<OrderResponse>> CompleteOrderAsync(long id) => throw new NotImplementedException();
        public Task<IApiResponse<OrderResponse>> ConfirmOrderAsync(long id) => throw new NotImplementedException();
        public Task<IApiResponse<object>> OpenOrderDisputeAsync(long id, OpenDisputeRequest request) => throw new NotImplementedException();
        public Task<IApiResponse<ProfileResponse>> GetProfileAsync() => throw new NotImplementedException();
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
        public Task<IApiResponse<PagedResult<ProviderSearchResult>>> SearchNearbyAsync(long? categoryId, long? serviceId, decimal? maxDistance, decimal? minPrice, decimal? maxPrice, decimal? minRating, int page, int pageSize)
        {
            SearchNearbyCalls++;
            if (_throwOnLoad) throw new InvalidOperationException("boom");
            return Task.FromResult<IApiResponse<PagedResult<ProviderSearchResult>>>(new FakeIApiResponse<PagedResult<ProviderSearchResult>>(_nearby));
        }
        public Task<IApiResponse<ProviderDetailResponse>> GetProviderDetailAsync(long id, decimal? lat, decimal? lng) => throw new NotImplementedException();
    }
}
