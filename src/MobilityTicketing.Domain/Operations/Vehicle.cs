using MobilityTicketing.Domain.Common;

namespace MobilityTicketing.Domain.Operations;

public sealed class Vehicle : Entity
{
    public required string OperatorId { get; init; }
    public required string VehicleNumber { get; init; }
    public required string Mode { get; init; }
    public int Capacity { get; init; }
}
