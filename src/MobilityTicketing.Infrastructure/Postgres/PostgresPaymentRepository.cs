using Dapper;
using MobilityTicketing.Application.Abstractions.Repositories;
using MobilityTicketing.Domain.Ticketing;
using Npgsql;

namespace MobilityTicketing.Infrastructure.Postgres;

public sealed class PostgresPaymentRepository(NpgsqlDataSource dataSource) : IPaymentRepository
{
    public async Task SaveAsync(Payment payment, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await connection.ExecuteAsync("""
            insert into payments (id, user_id, ticket_id, external_payment_reference, amount, currency, status, created_utc)
            values (@Id, @UserId, @TicketId, @ExternalPaymentReference, @Amount, @Currency, @Status, @CreatedUtc)
            """, payment);
    }

    public async Task<Payment?> GetByExternalReferenceAsync(string externalReference, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        return await connection.QueryFirstOrDefaultAsync<Payment>("""
            select id, user_id as UserId, ticket_id as TicketId, external_payment_reference as ExternalPaymentReference,
                   amount, currency, status, created_utc as CreatedUtc
            from payments
            where external_payment_reference = @externalReference
            """, new { externalReference });
    }
}
