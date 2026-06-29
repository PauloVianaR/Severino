using Refit;
using Severino.Mobile.Models;
using Severino.Mobile.Services;
using Severino.Mobile.Tests.Support;
using Severino.Mobile.ViewModels.Shared;

namespace Severino.Mobile.Tests.ViewModels.Shared;

public class LoginViewModelTests
{
    [Fact]
    public async Task Login_with_empty_fields_sets_validation_message()
    {
        var viewModel = new LoginViewModel(new FakeSeverinoApi(), new FakeTokenStorageService());

        await viewModel.LoginCommand.ExecuteAsync(null);

        Assert.Equal("Preencha email e senha.", viewModel.ErrorMessage);
        Assert.False(viewModel.IsBusy);
    }

    [Fact]
    public async Task Login_with_successful_client_auth_saves_tokens()
    {
        var api = new FakeSeverinoApi(new AuthResponse("access", "refresh", 3600, "Client", 42, "Cliente"));
        var tokenStorage = new FakeTokenStorageService();
        var viewModel = new LoginViewModel(api, tokenStorage)
        {
            Email = "  client@email.com  ",
            Password = "senha"
        };

        await viewModel.LoginCommand.ExecuteAsync(null);

        Assert.Equal(("access", "refresh", "Client", "42"), tokenStorage.SavedTokens);
        Assert.Equal(string.Empty, viewModel.ErrorMessage);
        Assert.False(viewModel.IsBusy);
        Assert.Equal(1, api.LoginCalls);
    }

    [Fact]
    public async Task Login_with_invalid_credentials_shows_error()
    {
        var api = new FakeSeverinoApi(returnSuccess: false);
        var viewModel = new LoginViewModel(api, new FakeTokenStorageService())
        {
            Email = "email@email.com",
            Password = "senha"
        };

        await viewModel.LoginCommand.ExecuteAsync(null);

        Assert.Equal("Email ou senha invalidos.", viewModel.ErrorMessage);
        Assert.False(viewModel.IsBusy);
    }

    [Fact]
    public async Task Login_with_exception_exposes_connection_error()
    {
        var api = new FakeSeverinoApi(throwOnLogin: true);
        var viewModel = new LoginViewModel(api, new FakeTokenStorageService())
        {
            Email = "email@email.com",
            Password = "senha"
        };

        await viewModel.LoginCommand.ExecuteAsync(null);

        Assert.StartsWith("Erro ao conectar: ", viewModel.ErrorMessage);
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
        private readonly bool _throwOnLogin;
        public int LoginCalls { get; private set; }

        public FakeSeverinoApi(AuthResponse? authResponse = null, bool returnSuccess = true, bool throwOnLogin = false)
        {
            _authResponse = authResponse;
            _returnSuccess = returnSuccess;
            _throwOnLogin = throwOnLogin;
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
            if (_throwOnLogin) throw new InvalidOperationException("network down");
            return Task.FromResult<IApiResponse<AuthResponse>>(new FakeIApiResponse<AuthResponse>(_returnSuccess ? _authResponse ?? new AuthResponse("access", "refresh", 3600, "Client", 42, "Cliente") : null, _returnSuccess));
        }
    }
}
