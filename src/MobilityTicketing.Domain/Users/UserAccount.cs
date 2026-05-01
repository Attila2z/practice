using MobilityTicketing.Domain.Common;

namespace MobilityTicketing.Domain.Users;

public sealed class UserAccount : Entity
{
    public required string Email { get; init; }
    public string? FullName { get; init; }
    public string? PhoneNumber { get; init; }
    public DateTime CreatedUtc { get; init; } = DateTime.UtcNow;
    public bool IsDisabled { get; set; }
}
