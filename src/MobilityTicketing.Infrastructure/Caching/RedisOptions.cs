namespace MobilityTicketing.Infrastructure.Caching;

public sealed class RedisOptions
{
    public string ConnectionString { get; set; } = "localhost:6379";
}
