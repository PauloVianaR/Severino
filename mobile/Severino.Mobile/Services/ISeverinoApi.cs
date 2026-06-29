using Refit;
using Severino.Mobile.Models;

namespace Severino.Mobile.Services;

public interface ISeverinoApi
{
    [Get("/api/health")]
    Task<IApiResponse<object>> GetHealthAsync();

    [Post("/api/auth/register/client")]
    Task<IApiResponse<AuthResponse>> RegisterClientAsync([Body] RegisterClientRequest request);

    [Post("/api/auth/register/provider")]
    Task<IApiResponse<AuthResponse>> RegisterProviderAsync([Body] RegisterProviderRequest request);

    [Post("/api/auth/login")]
    Task<IApiResponse<AuthResponse>> LoginAsync([Body] LoginRequest request);

    [Post("/api/auth/refresh")]
    Task<IApiResponse<AuthResponse>> RefreshAsync([Body] RefreshRequest request);

    [Post("/api/auth/logout")]
    Task<IApiResponse<object>> LogoutAsync([Body] RefreshRequest request);

    [Get("/api/auth/me")]
    Task<IApiResponse<MeResponse>> GetMeAsync();

    [Get("/api/services/categories")]
    Task<IApiResponse<List<CategoryResponse>>> GetCategoriesAsync();

    [Get("/api/services/categories/{id}")]
    Task<IApiResponse<CategoryDetailResponse>> GetCategoryAsync(long id);

    [Get("/api/services")]
    Task<IApiResponse<PagedResult<ServiceResponse>>> GetServicesAsync([Query] long? categoryId, [Query] string? search, [Query] int page, [Query] int pageSize);

    [Get("/api/services/{id}")]
    Task<IApiResponse<ServiceResponse>> GetServiceAsync(long id);

    [Get("/api/services/my")]
    Task<IApiResponse<List<ProviderServiceResponse>>> GetMyProviderServicesAsync();

    [Post("/api/services/my")]
    Task<IApiResponse<ProviderServiceResponse>> AddMyProviderServiceAsync([Body] AddProviderServiceRequest request);

    [Put("/api/services/my/{id}")]
    Task<IApiResponse<ProviderServiceResponse>> UpdateMyProviderServiceAsync(long id, [Body] UpdateProviderServiceRequest request);

    [Delete("/api/services/my/{id}")]
    Task<IApiResponse<object>> DeleteMyProviderServiceAsync(long id);

    // Orders
    [Get("/api/orders")]
    Task<IApiResponse<PagedResult<OrderResponse>>> GetOrdersAsync([Query] string? status, [Query] int page, [Query] int pageSize);

    [Get("/api/orders/{id}")]
    Task<IApiResponse<OrderDetailResponse>> GetOrderAsync(long id);

    [Post("/api/orders")]
    Task<IApiResponse<OrderResponse>> CreateOrderAsync([Body] CreateOrderRequest request);

    [Put("/api/orders/{id}/accept")]
    Task<IApiResponse<OrderResponse>> AcceptOrderAsync(long id);

    [Put("/api/orders/{id}/reject")]
    Task<IApiResponse<OrderResponse>> RejectOrderAsync(long id, [Body] RejectOrderRequest? request);

    [Put("/api/orders/{id}/start")]
    Task<IApiResponse<OrderResponse>> StartOrderAsync(long id);

    [Put("/api/orders/{id}/complete")]
    Task<IApiResponse<OrderResponse>> CompleteOrderAsync(long id);

    [Put("/api/orders/{id}/confirm")]
    Task<IApiResponse<OrderResponse>> ConfirmOrderAsync(long id);

    [Post("/api/orders/{id}/disputes")]
    Task<IApiResponse<object>> OpenOrderDisputeAsync(long id, [Body] OpenDisputeRequest request);

    // Profile
    [Get("/api/profile")]
    Task<IApiResponse<ProfileResponse>> GetProfileAsync();

    [Put("/api/profile")]
    Task<IApiResponse<ProfileResponse>> UpdateProfileAsync([Body] UpdateProfileRequest request);

    [Put("/api/profile/password")]
    Task<IApiResponse<object>> ChangePasswordAsync([Body] ChangePasswordRequest request);

    // Payments
    [Get("/api/payments")]
    Task<IApiResponse<List<PaymentResponse>>> GetPaymentsAsync();

    [Get("/api/payments/{id}")]
    Task<IApiResponse<PaymentResponse>> GetPaymentAsync(long id);

    [Post("/api/payments")]
    Task<IApiResponse<PaymentResponse>> CreatePaymentAsync([Body] CreatePaymentRequest request);

    [Get("/api/payments/{id}/status")]
    Task<IApiResponse<PaymentStatusResponse>> GetPaymentStatusAsync(long id);

    // Notifications
    [Get("/api/notifications")]
    Task<IApiResponse<List<NotificationResponse>>> GetNotificationsAsync();

    [Get("/api/notifications/unread-count")]
    Task<IApiResponse<UnreadCountResponse>> GetUnreadCountAsync();

    [Put("/api/notifications/{id}/read")]
    Task<IApiResponse<object>> MarkNotificationReadAsync(long id);

    [Put("/api/notifications/read-all")]
    Task<IApiResponse<object>> MarkAllNotificationsReadAsync();

    // Reviews
    [Post("/api/reviews")]
    Task<IApiResponse<ReviewResponse>> CreateReviewAsync([Body] CreateReviewRequest request);

    [Get("/api/search/services")]
    Task<IApiResponse<PagedResult<ProviderSearchResult>>> SearchServicesAsync(
        [Query] long? categoryId,
        [Query] long? serviceId,
        [Query] decimal lat,
        [Query] decimal lng,
        [Query] decimal? maxDistance,
        [Query] decimal? minPrice,
        [Query] decimal? maxPrice,
        [Query] decimal? minRating,
        [Query] int page,
        [Query] int pageSize);

    [Get("/api/search/nearby")]
    Task<IApiResponse<PagedResult<ProviderSearchResult>>> SearchNearbyAsync(
        [Query] long? categoryId,
        [Query] long? serviceId,
        [Query] decimal? maxDistance,
        [Query] decimal? minPrice,
        [Query] decimal? maxPrice,
        [Query] decimal? minRating,
        [Query] int page,
        [Query] int pageSize);

    [Get("/api/search/providers/{id}")]
    Task<IApiResponse<ProviderDetailResponse>> GetProviderDetailAsync(long id, [Query] decimal? lat, [Query] decimal? lng);
}
