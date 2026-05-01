using Dapper;
using MobilityTicketing.Application.Abstractions.Repositories;
using MobilityTicketing.Application.Reporting;
using Npgsql;

namespace MobilityTicketing.Infrastructure.Postgres;

public sealed class PostgresReportingRepository(NpgsqlDataSource dataSource) : IReportingRepository
{
    public async Task<IReadOnlyList<MonthlyRevenueRow>> GetMonthlyRevenueAsync(string cityId, string month, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        var rows = await connection.QueryAsync<MonthlyRevenueRow>("""
            select o.id as OperatorId,
                   o.name as OperatorName,
                   to_char(p.created_utc, 'YYYY-MM') as Month,
                   sum(p.amount) as GrossRevenue,
                   min(p.currency) as Currency,
                   count(*) as TicketCount
            from payments p
            join tickets t on t.id = p.ticket_id
            join trips tr on tr.id = t.trip_id
            join routes r on r.id = tr.route_id
            join operators o on o.id = r.operator_id
            where r.city_id = @cityId
              and to_char(p.created_utc, 'YYYY-MM') = @month
              and p.status = 'Captured'
            group by o.id, o.name, to_char(p.created_utc, 'YYYY-MM')
            order by GrossRevenue desc
            """, new { cityId, month });
        return rows.ToList();
    }
}
