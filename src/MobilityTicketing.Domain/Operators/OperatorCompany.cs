using MobilityTicketing.Domain.Common;

namespace MobilityTicketing.Domain.Operators;

public sealed class OperatorCompany : Entity
{
    public required string Name { get; init; }
    public required string SettlementAccount { get; init; }
    public string? SupportEmail { get; init; }
}
