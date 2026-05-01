namespace MobilityTicketing.Application.Abstractions.Caching;

public interface IAvailabilityCache
{
    Task<int?> GetRemainingSeatsAsync(string routeId, DateOnly serviceDate, CancellationToken cancellationToken = default);
    Task SetRemainingSeatsAsync(string routeId, DateOnly serviceDate, int remainingSeats, CancellationToken cancellationToken = default);
    Task DecrementRemainingSeatsAsync(string routeId, DateOnly serviceDate, int count, CancellationToken cancellationToken = default);
}
