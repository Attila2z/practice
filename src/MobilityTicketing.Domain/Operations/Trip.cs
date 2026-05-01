using MobilityTicketing.Domain.Common;

namespace MobilityTicketing.Domain.Operations;

public sealed class Trip : Entity
{
    public required string RouteId { get; init; }
    public required string VehicleId { get; init; }
    public DateOnly ServiceDate { get; init; }
    public DateTime ScheduledDepartureUtc { get; init; }
    public DateTime ScheduledArrivalUtc { get; init; }
    public string Direction { get; init; } = "outbound";
    public int Capacity { get; init; }
    public int ReservedSeats { get; set; }
    public string Status { get; set; } = "Scheduled";
}
