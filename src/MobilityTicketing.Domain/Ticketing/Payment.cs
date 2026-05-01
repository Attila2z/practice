using MobilityTicketing.Domain.Common;

namespace MobilityTicketing.Domain.Ticketing;

public sealed class Payment : Entity
{
    public required string UserId { get; init; }
    public string? TicketId { get; init; }
    public required string ExternalPaymentReference { get; init; }
    public double Amount { get; init; }
    public required string Currency { get; init; }
    public required string Status { get; init; }
    public DateTime CreatedUtc { get; init; } = DateTime.UtcNow;
}
