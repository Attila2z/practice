namespace MobilityTicketing.Domain.Events;

public sealed record TicketPurchasedEvent(
    string TicketId,
    string UserId,
    string? TripId,
    string ProductCode,
    double Amount,
    string Currency,
    DateTime PurchasedUtc);
