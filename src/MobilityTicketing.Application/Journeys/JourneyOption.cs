namespace MobilityTicketing.Application.Journeys;

public sealed record JourneyOption(
    string RouteId,
    string RouteName,
    string Mode,
    string FromStopId,
    string ToStopId,
    DateTime DepartureUtc,
    DateTime ArrivalUtc,
    int AvailableSeats,
    double Price,
    string Currency);
