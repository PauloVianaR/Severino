namespace Severino.Api.Services.Payment;

public interface IPagBankService
{
    Task<string> CreateOrderPagBankAsync(decimal amount, CancellationToken cancellationToken = default);
    Task<string> CapturePaymentAsync(string pagBankOrderId, CancellationToken cancellationToken = default);
    Task<string> RefundPaymentAsync(string pagBankOrderId, CancellationToken cancellationToken = default);
}
