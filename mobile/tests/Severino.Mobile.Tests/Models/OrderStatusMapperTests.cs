using Severino.Mobile.Models;

namespace Severino.Mobile.Tests.Models;

public class OrderStatusMapperTests
{
    [Theory]
    [InlineData("pending", OrderStatus.Pending)]
    [InlineData("accepted", OrderStatus.Accepted)]
    [InlineData("in_progress", OrderStatus.InProgress)]
    [InlineData("completed", OrderStatus.Completed)]
    [InlineData("confirmed", OrderStatus.Completed)]
    [InlineData("cancelled", OrderStatus.Dispute)]
    [InlineData("unknown", OrderStatus.Pending)]
    [InlineData("PENDING", OrderStatus.Pending)]
    public void FromApi_maps_expected_statuses(string status, OrderStatus expected)
    {
        var result = OrderStatusMapper.FromApi(status);

        Assert.Equal(expected, result);
    }
}