namespace MobilityTicketing.Application.Abstractions.Payments;

public interface IPaymentGateway
{
    Task<GatewayPaymentResult> ChargeAsync(string userId, string paymentToken, double amount, string currency, CancellationToken cancellationToken = default);
}

public sealed record GatewayPaymentResult(string ExternalReference, string Status);
