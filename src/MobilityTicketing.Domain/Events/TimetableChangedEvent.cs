namespace MobilityTicketing.Domain.Events;

public sealed record TimetableChangedEvent(
    string RouteId,
    string OperatorId,
    DateOnly ServiceDate,
    DateTime ChangedUtc);
