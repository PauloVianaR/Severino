namespace Severino.AdminWeb.Services;

public class UserDto
{
    public ulong Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string Role { get; set; } = "Client";
    public string Status { get; set; } = "Active";
    public bool IsActive => Status == "Active";
    public DateTime? LastLoginAt { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class DisputeDto
{
    public ulong Id { get; set; }
    public ulong AppointmentId { get; set; }
    public ulong OpenedByUserId { get; set; }
    public string OpenedByName { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
}

public class RecentOrderDto
{
    public ulong Id { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string ProviderName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal BaseAmount { get; set; }
    public decimal? FinalAmount { get; set; }
    public DateTime? DesiredAt { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class DashboardStats
{
    public int TotalUsers { get; set; }
    public int OrdersToday { get; set; }
    public decimal RevenueToday { get; set; }
    public int OpenDisputes { get; set; }
    public List<decimal> ChartData { get; set; } = new();
    public List<RecentOrderDto> RecentOrders { get; set; } = new();
}
