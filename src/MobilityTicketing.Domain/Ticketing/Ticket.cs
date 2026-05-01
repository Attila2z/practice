using MobilityTicketing.Domain.Common;

namespace MobilityTicketing.Domain.Ticketing;

public sealed class Ticket : Entity
{
    public required string UserId { get; init; }
    public string? TripId { get; init; }
    public required string ProductCode { get; init; }
    public required string TicketCode { get; init; }
    public required string Status { get; set; }
    public double Price { get; init; }
    public required string Currency { get; init; }
    public DateTime ValidFromUtc { get; init; }
    public DateTime ValidUntilUtc { get; init; }
    public DateTime PurchasedUtc { get; init; } = DateTime.UtcNow;
}
