using MobilityTicketing.Domain.Common;

namespace MobilityTicketing.Domain.Ticketing;

public sealed class ValidationRecord : Entity
{
    public required string TicketId { get; init; }
    public required string TicketCode { get; init; }
    public required string VehicleId { get; init; }
    public required string StopId { get; init; }
    public required string DeviceId { get; init; }
    public required string Result { get; init; }
    public DateTime ValidationUtc { get; init; } = DateTime.UtcNow;
}
