using MobilityTicketing.Domain.Common;

namespace MobilityTicketing.Domain.Network;

public sealed class Stop : Entity
{
    public required string CityId { get; init; }
    public required string Name { get; init; }
    public double Latitude { get; init; }
    public double Longitude { get; init; }
}
