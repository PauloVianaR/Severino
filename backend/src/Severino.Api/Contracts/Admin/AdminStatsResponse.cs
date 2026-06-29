namespace Severino.Api.Contracts.Admin;

public sealed record AdminStatsResponse(
    int TotalUsers,
    int TotalClients,
    int TotalProviders,
    int TotalAdmins,
    int TotalOrders,
    int OrdersPending,
    int OrdersAccepted,
    int OrdersInProgress,
    int OrdersCompleted,
    int OrdersCancelled,
    decimal TotalRevenue,
    List<DailyRevenue> DailyRevenue);

public sealed record DailyRevenue(DateTime Date, decimal Revenue);
