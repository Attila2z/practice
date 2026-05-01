namespace MobilityTicketing.Application.Operators;

public sealed record TimetableEntryDto(
    string RouteId,
    string TripId,
    string VehicleId,
    DateOnly ServiceDate,
    DateTime DepartureUtc,
    DateTime ArrivalUtc,
    int Capacity);
