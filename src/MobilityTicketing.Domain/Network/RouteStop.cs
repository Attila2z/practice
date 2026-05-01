namespace MobilityTicketing.Domain.Network;

public sealed class RouteStop
{
    public required string RouteId { get; init; }
    public required string StopId { get; init; }
    public int Sequence { get; init; }
    public int DefaultTravelMinutesFromPrevious { get; init; }
}
