using MobilityTicketing.Application.Abstractions.Caching;
using StackExchange.Redis;

namespace MobilityTicketing.Infrastructure.Caching;

public sealed class RedisAvailabilityCache(IConnectionMultiplexer redis) : IAvailabilityCache
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task<int?> GetRemainingSeatsAsync(string routeId, DateOnly serviceDate, CancellationToken cancellationToken = default)
    {
        var value = await _db.StringGetAsync(Key(routeId, serviceDate));
        return value.HasValue ? (int)value : null;
    }

    public Task SetRemainingSeatsAsync(string routeId, DateOnly serviceDate, int remainingSeats, CancellationToken cancellationToken = default)
        => _db.StringSetAsync(Key(routeId, serviceDate), remainingSeats, TimeSpan.FromHours(8));

    public Task DecrementRemainingSeatsAsync(string routeId, DateOnly serviceDate, int count, CancellationToken cancellationToken = default)
        => _db.StringDecrementAsync(Key(routeId, serviceDate), count);

    private static RedisKey Key(string routeId, DateOnly serviceDate)
        => $"availability:{routeId}:{serviceDate:yyyyMMdd}";
}
