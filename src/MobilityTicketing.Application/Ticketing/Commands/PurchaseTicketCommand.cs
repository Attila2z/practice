namespace MobilityTicketing.Application.Ticketing.Commands;

public sealed record PurchaseTicketCommand(
    string UserId,
    string TripId,
    string ProductCode,
    string PaymentToken,
    double? ClientQuotedPrice,
    string Currency);
