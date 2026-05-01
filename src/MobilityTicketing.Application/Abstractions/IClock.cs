namespace MobilityTicketing.Application.Abstractions;

public interface IClock
{
    DateTime UtcNow { get; }
}
