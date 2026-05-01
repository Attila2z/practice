using MobilityTicketing.Domain.Common;

namespace MobilityTicketing.Domain.Pricing;

public sealed class Product : Entity
{
    public required string ProductCode { get; init; }
    public required string Name { get; init; }
    public required string CityId { get; init; }
    public int ValidMinutes { get; init; }
    public double Price { get; init; }
    public required string Currency { get; init; }
    public bool IsActive { get; set; } = true;
}
