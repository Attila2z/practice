namespace MobilityTicketing.Application.Journeys;

public sealed record JourneySearchRequest(
    string CityId,
    string FromStopId,
    string ToStopId,
    DateTime DepartureAfterUtc,
    int PassengerCount);
