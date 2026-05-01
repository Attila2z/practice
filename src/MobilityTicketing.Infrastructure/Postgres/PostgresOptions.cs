namespace MobilityTicketing.Infrastructure.Postgres;

public sealed class PostgresOptions
{
    public string ConnectionString { get; set; } = "Host=localhost;Port=5432;Database=mobility;Username=mobility;Password=mobility";
}
