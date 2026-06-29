namespace Severino.Api.Services.Payment;

public class PagBankService : IPagBankService
{
    private readonly ILogger<PagBankService> _logger;

    public PagBankService(ILogger<PagBankService> logger)
    {
        _logger = logger;
    }

    public Task<string> CreateOrderPagBankAsync(decimal amount, CancellationToken cancellationToken = default)
    {
        var orderId = $"PAG-{Guid.NewGuid():N}";
        _logger.LogInformation("[PAGBANK STUB] CreateOrderPagBankAsync amount={Amount} mockOrderId={OrderId}", amount, orderId);
        return Task.FromResult(orderId);
    }

    public Task<string> CapturePaymentAsync(string pagBankOrderId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("[PAGBANK STUB] CapturePaymentAsync orderId={OrderId}", pagBankOrderId);
        return Task.FromResult($"CAPTURED-{pagBankOrderId}");
    }

    public Task<string> RefundPaymentAsync(string pagBankOrderId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("[PAGBANK STUB] RefundPaymentAsync orderId={OrderId}", pagBankOrderId);
        return Task.FromResult($"REFUNDED-{pagBankOrderId}");
    }
}
