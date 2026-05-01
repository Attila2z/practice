using MobilityTicketing.Domain.Operations;

namespace MobilityTicketing.Application.Abstractions.Repositories;

public interface ITripRepository
{
    Task<Trip?> GetByIdAsync(string tripId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Trip>> GetUpcomingTripsForRouteAsync(string routeId, DateTime afterUtc, CancellationToken cancellationToken = default);
    Task IncrementReservedSeatsAsync(string tripId, int count, CancellationToken cancellationToken = default);
    Task ReplaceTimetableAsync(string routeId, IReadOnlyList<Trip> trips, CancellationToken cancellationToken = default);
}
