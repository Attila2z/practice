using Dapper;
using MobilityTicketing.Application.Abstractions.Repositories;
using MobilityTicketing.Domain.Operations;
using Npgsql;

namespace MobilityTicketing.Infrastructure.Postgres;

public sealed class PostgresTripRepository(NpgsqlDataSource dataSource) : ITripRepository
{
    public async Task<Trip?> GetByIdAsync(string tripId, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<Trip>("""
            select id, route_id as RouteId, vehicle_id as VehicleId, service_date as ServiceDate,
                   scheduled_departure_utc as ScheduledDepartureUtc, scheduled_arrival_utc as ScheduledArrivalUtc,
                   direction, capacity, reserved_seats as ReservedSeats, status
            from trips
            where id = @tripId
            """, new { tripId });
    }

    public async Task<IReadOnlyList<Trip>> GetUpcomingTripsForRouteAsync(string routeId, DateTime afterUtc, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        var rows = await connection.QueryAsync<Trip>("""
            select id, route_id as RouteId, vehicle_id as VehicleId, service_date as ServiceDate,
                   scheduled_departure_utc as ScheduledDepartureUtc, scheduled_arrival_utc as ScheduledArrivalUtc,
                   direction, capacity, reserved_seats as ReservedSeats, status
            from trips
            where route_id = @routeId
              and scheduled_departure_utc >= @afterUtc
              and status = 'Scheduled'
            order by scheduled_departure_utc
            limit 50
            """, new { routeId, afterUtc });
        return rows.ToList();
    }

    public async Task IncrementReservedSeatsAsync(string tripId, int count, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await connection.ExecuteAsync("""
            update trips
            set reserved_seats = reserved_seats + @count
            where id = @tripId
            """, new { tripId, count });
    }

    public async Task ReplaceTimetableAsync(string routeId, IReadOnlyList<Trip> trips, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);

        await connection.ExecuteAsync("delete from trips where route_id = @routeId", new { routeId });

        foreach (var trip in trips)
        {
            await connection.ExecuteAsync("""
                insert into trips (id, route_id, vehicle_id, service_date, scheduled_departure_utc, scheduled_arrival_utc, direction, capacity, reserved_seats, status)
                values (@Id, @RouteId, @VehicleId, @ServiceDate, @ScheduledDepartureUtc, @ScheduledArrivalUtc, @Direction, @Capacity, @ReservedSeats, @Status)
                """, trip);
        }
    }
}
