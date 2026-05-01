namespace MobilityTicketing.Application.Ticketing.Models;

public sealed record TicketValidationResult(
    string TicketId,
    bool Accepted,
    string Reason,
    DateTime ValidationUtc);
