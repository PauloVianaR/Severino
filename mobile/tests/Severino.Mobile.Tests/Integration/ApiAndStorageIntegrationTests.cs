using Severino.Mobile.Models;
using Severino.Mobile.Services;
using Severino.Mobile.Tests.Support;
using Severino.Mobile.ViewModels.Shared;
using Refit;

namespace Severino.Mobile.Tests.Integration;

public class ApiAndStorageIntegrationTests
{
    [Fact]
    public async Task Login_flow_persists_tokens_and_respects_trimmed_email()
    {
        var api = new FakeSeverinoApi(new AuthResponse("access-token", "refresh-token", 3600, "Provider", 99, "Prestador"));
        var storage = new FakeTokenStorageService();
        var viewModel = new LoginViewModel(api, storage)
        {
            Email = "  provider@severino.com  ",
            Password = "123456"
        };

        await viewModel.LoginCommand.ExecuteAsync(null);

        Assert.Equal(("access-token", "refresh-token", "Provider", "99"), storage.SavedTokens);
        Assert.Equal(string.Empty, viewModel.ErrorMessage);
        Assert.Equal(1, api.LoginCalls);
    }

    [Fact]
    public async Task Login_flow_keeps_error_message_when_api_fails()
    {
        var api = new FakeSeverinoApi(returnSuccess: false);
        var viewModel = new LoginViewModel(api, new FakeTokenStorageService())
        {
            Email = "client@severino.com",
            Password = "senha"
        };

        await viewModel.LoginCommand.ExecuteAsync(null);

        Assert.Equal("Email ou senha invalidos.", viewModel.ErrorMessage);
        Assert.False(viewModel.IsBusy);
    }

    private sealed class FakeTokenStorageService : ITokenStorageService
    {
        public (string Access, string Refresh, string Role, string UserId)? SavedTokens { get; private set; }

        public Task<string?> GetAccessTokenAsync() => Task.FromResult<string?>(null);
        public Task<string?> GetRefreshTokenAsync() => Task.FromResult<string?>(null);
        public Task<string?> GetRoleAsync() => Task.FromResult<string?>(null);
        public Task<string?> GetUserIdAsync() => Task.FromResult<string?>(null);

        public Task SaveTokensAsync(string accessToken, string refreshToken, string role, string usuarioId)
        {
            SavedTokens = (accessToken, refreshToken, role, usuarioId);
            return Task.CompletedTask;
        }

        public Task ClearAsync() => Task.CompletedTask;
    }

    private sealed class FakeSeverinoApi : ISeverinoApi
    {
        private readonly AuthResponse? _authResponse;
        private readonly bool _returnSuccess;
        public int LoginCalls { get; private set; }

        public FakeSeverinoApi(AuthResponse? authResponse = null, bool returnSuccess = true)
        {
            _authResponse = authResponse;
            _returnSuccess = returnSuccess;
        }

        public Task<IApiResponse<object>> GetHealthAsync() => throw new NotImplementedException();
        public Task<IApiResponse<AuthResponse>> RegisterClientAsync(RegisterClientRequest request) => throw new NotImplementedException();
        public Task<IApiResponse<AuthResponse>> RegisterProviderAsync(RegisterProviderRequest request) => throw new NotImplementedException();
        public Task<IApiResponse<AuthResponse>> RefreshAsync(RefreshRequest request) => throw new NotImplementedException();
        public Task<IApiResponse<object>> LogoutAsync(RefreshRequest request) => throw new NotImplementedException();
        public Task<IApiResponse<MeResponse>> GetMeAsync() => throw new NotImplementedException();
        public Task<IApiResponse<List<CategoryResponse>>> GetCategoriesAsync() => throw new NotImplementedException();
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
        public Task<IApiResponse<PagedResult<ProviderSearchResult>>> SearchNearbyAsync(long? categoryId, long? serviceId, decimal? maxDistance, decimal? minPrice, decimal? maxPrice, decimal? minRating, int page, int pageSize) => throw new NotImplementedException();
        public Task<IApiResponse<ProviderDetailResponse>> GetProviderDetailAsync(long id, decimal? lat, decimal? lng) => throw new NotImplementedException();

        public Task<IApiResponse<AuthResponse>> LoginAsync(LoginRequest request)
        {
            LoginCalls++;
            return Task.FromResult<IApiResponse<AuthResponse>>(new FakeIApiResponse<AuthResponse>(_returnSuccess ? _authResponse ?? new AuthResponse("access-token", "refresh-token", 3600, "Provider", 99, "Prestador") : null, _returnSuccess));
        }
    }
}