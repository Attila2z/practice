using Dapper;
using MobilityTicketing.Application.Abstractions.Repositories;
using MobilityTicketing.Domain.Ticketing;
using Npgsql;

namespace MobilityTicketing.Infrastructure.Postgres;

public sealed class PostgresTicketRepository(NpgsqlDataSource dataSource) : ITicketRepository
{
    public async Task<Ticket?> GetByIdAsync(string ticketId, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<Ticket>("""
            select id, user_id as UserId, trip_id as TripId, product_code as ProductCode,
                   ticket_code as TicketCode, status, price, currency,
                   valid_from_utc as ValidFromUtc, valid_until_utc as ValidUntilUtc,
                   purchased_utc as PurchasedUtc
            from tickets
            where id = @ticketId
            """, new { ticketId });
    }

    public async Task<Ticket?> GetByCodeAsync(string ticketCode, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        return await connection.QueryFirstOrDefaultAsync<Ticket>("""
            select id, user_id as UserId, trip_id as TripId, product_code as ProductCode,
                   ticket_code as TicketCode, status, price, currency,
                   valid_from_utc as ValidFromUtc, valid_until_utc as ValidUntilUtc,
                   purchased_utc as PurchasedUtc
            from tickets
            where ticket_code = @ticketCode
            order by purchased_utc desc
            """, new { ticketCode });
    }

    public async Task SaveAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await connection.ExecuteAsync("""
            insert into tickets (id, user_id, trip_id, product_code, ticket_code, status, price, currency, valid_from_utc, valid_until_utc, purchased_utc)
            values (@Id, @UserId, @TripId, @ProductCode, @TicketCode, @Status, @Price, @Currency, @ValidFromUtc, @ValidUntilUtc, @PurchasedUtc)
            """, ticket);
    }

    public async Task UpdateStatusAsync(string ticketId, string status, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await connection.ExecuteAsync("""
            update tickets
            set status = @status
            where id = @ticketId
            """, new { ticketId, status });
    }

    public async Task AddValidationAsync(ValidationRecord validation, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await connection.ExecuteAsync("""
            insert into validations (id, ticket_id, ticket_code, vehicle_id, stop_id, device_id, result, validation_utc)
            values (@Id, @TicketId, @TicketCode, @VehicleId, @StopId, @DeviceId, @Result, @ValidationUtc)
            """, validation);
    }

    public async Task<IReadOnlyList<ValidationRecord>> GetValidationsByTicketCodeAsync(string ticketCode, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        var rows = await connection.QueryAsync<ValidationRecord>("""
            select id, ticket_id as TicketId, ticket_code as TicketCode, vehicle_id as VehicleId,
                   stop_id as StopId, device_id as DeviceId, result, validation_utc as ValidationUtc
            from validations
            where ticket_code = @ticketCode
            order by validation_utc desc
            """, new { ticketCode });
        return rows.ToList();
    }
}
