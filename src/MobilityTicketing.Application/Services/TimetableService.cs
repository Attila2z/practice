using MobilityTicketing.Application.Abstractions;
using MobilityTicketing.Application.Abstractions.Repositories;
using MobilityTicketing.Application.Operators;
using MobilityTicketing.Domain.Events;
using MobilityTicketing.Domain.Operations;

namespace MobilityTicketing.Application.Services;

public sealed class TimetableService(
    ITripRepository trips,
    IEventPublisher events,
    IClock clock)
{
    public async Task ReplaceRouteTimetableAsync(string operatorId, string routeId, IReadOnlyList<TimetableEntryDto> entries, CancellationToken cancellationToken = default)
    {
        var replacement = entries.Select(e => new Trip
        {
            RouteId = routeId,
            VehicleId = e.VehicleId,
            ServiceDate = e.ServiceDate,
            ScheduledDepartureUtc = e.DepartureUtc,
            ScheduledArrivalUtc = e.ArrivalUtc,
            Capacity = e.Capacity,
            ReservedSeats = 0,
            Status = "Scheduled"
        }).ToList();

        await trips.ReplaceTimetableAsync(routeId, replacement, cancellationToken);

        foreach (var serviceDate in replacement.Select(x => x.ServiceDate).Distinct())
        {
            await events.PublishAsync(new TimetableChangedEvent(routeId, operatorId, serviceDate, clock.UtcNow), cancellationToken);
        }
    }
}
