using System.Text.Json.Serialization;

namespace Severino.Mobile.Models;

// Orders
public sealed record OrderResponse(
    [property: JsonPropertyName("id")] ulong Id,
    [property: JsonPropertyName("serviceName")] string ServiceName,
    [property: JsonPropertyName("providerName")] string? ProviderName,
    [property: JsonPropertyName("clientName")] string? ClientName,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("totalPrice")] decimal TotalPrice,
    [property: JsonPropertyName("createdAt")] DateTime CreatedAt);

public sealed record OrderDetailResponse(
    [property: JsonPropertyName("id")] ulong Id,
    [property: JsonPropertyName("serviceName")] string ServiceName,
    [property: JsonPropertyName("providerName")] string? ProviderName,
    [property: JsonPropertyName("clientName")] string? ClientName,
    [property: JsonPropertyName("providerPhone")] string? ProviderPhone,
    [property: JsonPropertyName("clientPhone")] string? ClientPhone,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("baseAmount")] decimal BaseAmount,
    [property: JsonPropertyName("finalAmount")] decimal? FinalAmount,
    [property: JsonPropertyName("scheduledDate")] DateTime? ScheduledDate,
    [property: JsonPropertyName("notes")] string? Notes,
    [property: JsonPropertyName("createdAt")] DateTime CreatedAt,
    [property: JsonPropertyName("updatedAt")] DateTime UpdatedAt,
    [property: JsonPropertyName("timeline")] List<OrderTimelineEvent>? Timeline);

public sealed record OrderTimelineEvent(
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("timestamp")] DateTime Timestamp,
    [property: JsonPropertyName("notes")] string? Notes);

public sealed record CreateOrderRequest(
    [property: JsonPropertyName("providerServiceId")] ulong ProviderServiceId,
    [property: JsonPropertyName("scheduledDate")] DateTime? ScheduledDate,
    [property: JsonPropertyName("notes")] string? Notes);

public sealed record RejectOrderRequest(
    [property: JsonPropertyName("reason")] string? Reason);

public sealed record OpenDisputeRequest(
    [property: JsonPropertyName("reason")] string Reason,
    [property: JsonPropertyName("description")] string? Description);

// Profile
public sealed record ProfileResponse(
    [property: JsonPropertyName("userId")] ulong UserId,
    [property: JsonPropertyName("fullName")] string FullName,
    [property: JsonPropertyName("email")] string Email,
    [property: JsonPropertyName("phone")] string? Phone,
    [property: JsonPropertyName("role")] string Role,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("taxId")] string? TaxId,
    [property: JsonPropertyName("birthDate")] DateOnly? BirthDate,
    [property: JsonPropertyName("primaryDocument")] string? PrimaryDocument,
    [property: JsonPropertyName("description")] string? Description,
    [property: JsonPropertyName("latitude")] decimal? Latitude,
    [property: JsonPropertyName("longitude")] decimal? Longitude,
    [property: JsonPropertyName("radiusKm")] decimal? RadiusKm,
    [property: JsonPropertyName("defaultServiceRadiusKm")] decimal? DefaultServiceRadiusKm,
    [property: JsonPropertyName("averageRating")] decimal? AverageRating,
    [property: JsonPropertyName("totalReviews")] int? TotalReviews,
    [property: JsonPropertyName("createdAt")] DateTime CreatedAt);

public sealed record UpdateProfileRequest(
    [property: JsonPropertyName("fullName")] string? FullName,
    [property: JsonPropertyName("phone")] string? Phone,
    [property: JsonPropertyName("taxId")] string? TaxId,
    [property: JsonPropertyName("birthDate")] DateOnly? BirthDate,
    [property: JsonPropertyName("primaryDocument")] string? PrimaryDocument,
    [property: JsonPropertyName("description")] string? Description,
    [property: JsonPropertyName("latitude")] decimal? Latitude,
    [property: JsonPropertyName("longitude")] decimal? Longitude,
    [property: JsonPropertyName("radiusKm")] decimal? RadiusKm,
    [property: JsonPropertyName("defaultServiceRadiusKm")] decimal? DefaultServiceRadiusKm);

public sealed record ChangePasswordRequest(
    [property: JsonPropertyName("currentPassword")] string CurrentPassword,
    [property: JsonPropertyName("newPassword")] string NewPassword);

// Payments
public sealed record PaymentResponse(
    [property: JsonPropertyName("id")] ulong Id,
    [property: JsonPropertyName("orderId")] ulong OrderId,
    [property: JsonPropertyName("grossAmount")] decimal GrossAmount,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("gateway")] string Gateway,
    [property: JsonPropertyName("paymentMethod")] string? PaymentMethod,
    [property: JsonPropertyName("paidAt")] DateTime? PaidAt,
    [property: JsonPropertyName("createdAt")] DateTime CreatedAt);

public sealed record CreatePaymentRequest(
    [property: JsonPropertyName("orderId")] ulong OrderId,
    [property: JsonPropertyName("method")] string Method,
    [property: JsonPropertyName("cardToken")] string? CardToken);

public sealed record PaymentStatusResponse(
    [property: JsonPropertyName("id")] ulong Id,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("message")] string Message);

// Notifications
public sealed record NotificationResponse(
    [property: JsonPropertyName("id")] ulong Id,
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("message")] string Message,
    [property: JsonPropertyName("referenceType")] string? ReferenceType,
    [property: JsonPropertyName("referenceId")] ulong? ReferenceId,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("readAt")] DateTime? ReadAt,
    [property: JsonPropertyName("createdAt")] DateTime CreatedAt);

public sealed record UnreadCountResponse(
    [property: JsonPropertyName("count")] int Count);

// Reviews
public sealed record ReviewResponse(
    [property: JsonPropertyName("id")] ulong Id,
    [property: JsonPropertyName("orderId")] ulong OrderId,
    [property: JsonPropertyName("providerId")] ulong ProviderId,
    [property: JsonPropertyName("providerName")] string ProviderName,
    [property: JsonPropertyName("rating")] int Rating,
    [property: JsonPropertyName("comment")] string? Comment,
    [property: JsonPropertyName("clientName")] string ClientName,
    [property: JsonPropertyName("createdAt")] DateTime CreatedAt);

public sealed record CreateReviewRequest(
    [property: JsonPropertyName("orderId")] ulong OrderId,
    [property: JsonPropertyName("rating")] int Rating,
    [property: JsonPropertyName("comment")] string? Comment);
