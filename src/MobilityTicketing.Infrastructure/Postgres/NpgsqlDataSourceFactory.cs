using Microsoft.Extensions.Options;
using Npgsql;

namespace MobilityTicketing.Infrastructure.Postgres;

public sealed class NpgsqlDataSourceFactory(IOptions<PostgresOptions> options)
{
    public NpgsqlDataSource Create()
        => NpgsqlDataSource.Create(options.Value.ConnectionString);
}
