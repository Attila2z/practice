using MobilityTicketing.Application.Abstractions.Payments;

namespace MobilityTicketing.Infrastructure.Payments;

public sealed class DemoPaymentGateway : IPaymentGateway
{
    public Task<GatewayPaymentResult> ChargeAsync(string userId, string paymentToken, double amount, string currency, CancellationToken cancellationToken = default)
    {
        var reference = $"demo-{userId}-{DateTime.UtcNow:yyyyMMddHHmmssfff}";
        return Task.FromResult(new GatewayPaymentResult(reference, "Captured"));
    }
}
