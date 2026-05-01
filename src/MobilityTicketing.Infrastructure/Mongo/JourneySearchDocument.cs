namespace MobilityTicketing.Infrastructure.Mongo;

public sealed class JourneySearchDocument
{
    public string Id { get; set; } = default!;
    public string CityId { get; set; } = default!;
    public string RouteId { get; set; } = default!;
    public string RouteName { get; set; } = default!;
    public string Mode { get; set; } = default!;
    public string FromStopId { get; set; } = default!;
    public string FromStopName { get; set; } = default!;
    public string ToStopId { get; set; } = default!;
    public string ToStopName { get; set; } = default!;
    public List<JourneySearchDepartureDocument> Departures { get; set; } = [];
    public double Price { get; set; }
    public string Currency { get; set; } = "DKK";
}

public sealed class JourneySearchDepartureDocument
{
    public string TripId { get; set; } = default!;
    public DateTime DepartureUtc { get; set; }
    public DateTime ArrivalUtc { get; set; }
    public int AvailableSeats { get; set; }
}
