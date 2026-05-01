using Dapper;
using MobilityTicketing.Application.Abstractions.Repositories;
using MobilityTicketing.Domain.Pricing;
using Npgsql;

namespace MobilityTicketing.Infrastructure.Postgres;

public sealed class PostgresProductRepository(NpgsqlDataSource dataSource) : IProductRepository
{
    public async Task<Product?> GetActiveProductAsync(string cityId, string productCode, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        return await connection.QueryFirstOrDefaultAsync<Product>("""
            select id, product_code as ProductCode, name, city_id as CityId,
                   valid_minutes as ValidMinutes, price, currency, is_active as IsActive
            from products
            where city_id = @cityId and product_code = @productCode and is_active = true
            """, new { cityId, productCode });
    }
}
