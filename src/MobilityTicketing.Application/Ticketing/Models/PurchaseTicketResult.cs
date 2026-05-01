namespace MobilityTicketing.Application.Ticketing.Models;

public sealed record PurchaseTicketResult(
    string TicketId,
    string TicketCode,
    string Status,
    DateTime ValidFromUtc,
    DateTime ValidUntilUtc);
