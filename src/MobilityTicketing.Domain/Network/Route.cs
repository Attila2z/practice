using MobilityTicketing.Domain.Common;

namespace MobilityTicketing.Domain.Network;

public sealed class Route : Entity
{
    public required string CityId { get; init; }
    public required string OperatorId { get; init; }
    public required string Mode { get; init; }
    public required string ShortName { get; init; }
    public required string DisplayName { get; init; }
    public bool IsActive { get; set; } = true;
}
