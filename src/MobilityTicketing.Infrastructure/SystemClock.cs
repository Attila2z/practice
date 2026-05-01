using MobilityTicketing.Application.Abstractions;

namespace MobilityTicketing.Infrastructure;

public sealed class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}
