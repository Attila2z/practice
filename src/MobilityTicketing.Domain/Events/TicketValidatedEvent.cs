namespace MobilityTicketing.Domain.Events;

public sealed record TicketValidatedEvent(
    string TicketId,
    string TicketCode,
    string VehicleId,
    string StopId,
    string DeviceId,
    string Result,
    DateTime ValidationUtc);
