using System.Text.Json.Serialization;

namespace Severino.Mobile.Models;

public static class OrderStatusMapper
{
    public static OrderStatus FromApi(string status)
    {
        return status.ToLowerInvariant() switch
        {
            "pending" => OrderStatus.Pending,
            "accepted" => OrderStatus.Accepted,
            "in_progress" => OrderStatus.InProgress,
            "completed" or "confirmed" => OrderStatus.Completed,
            "cancelled" => OrderStatus.Dispute,
            _ => OrderStatus.Pending
        };
    }
}

public sealed record BannerItem(
    string Title,
    string Subtitle,
    string ColorHex);

public sealed record CategoryItem(
    ulong Id,
    string Name,
    string Icon,
    string ColorHex);

public sealed record RecentServiceItem(
    string ServiceName,
    string ProviderName,
    string DateLabel);

public sealed record TopProviderItem(
    ulong Id,
    string Name,
    string AvatarEmoji,
    decimal Rating,
    int TotalReviews,
    double DistanceKm,
    string Service);

public enum OrderStatus
{
    Pending,
    Accepted,
    InProgress,
    Completed,
    Dispute
}

public sealed record OrderItem(
    ulong Id,
    string ServiceName,
    string ProviderName,
    string? ProviderPhone,
    OrderStatus Status,
    string DateLabel,
    decimal? Price,
    string? Address,
    string? Notes);

public sealed record ChatMessage(
    ulong Id,
    string Text,
    bool IsFromMe,
    string TimeLabel);

public sealed record NotificationItem(
    ulong Id,
    string Title,
    string Body,
    string TimeLabel,
    bool IsRead);

public sealed record DisputeItem(
    ulong Id,
    string ClientName,
    string ProviderName,
    string ServiceName,
    string Reason,
    string Status,
    string DateLabel);

public sealed record AdminStats(
    int TotalUsers,
    int TotalOrdersToday,
    decimal RevenueToday,
    int PendingDisputes);

public sealed record AdminUserItem(
    ulong Id,
    string FullName,
    string Email,
    string Role,
    bool IsActive,
    string? AvatarUrl);

public sealed record AdminCategoryItem(
    ulong Id,
    string Name,
    string Icon,
    int ServiceCount,
    bool IsActive);

public sealed record AdminServiceItem(
    ulong Id,
    string Name,
    string CategoryName,
    decimal? BasePrice,
    int ProviderCount,
    bool IsActive);
