using System.Text.Json;
using MobilityTicketing.Application.Abstractions.Caching;
using MobilityTicketing.Application.Journeys;
using StackExchange.Redis;

namespace MobilityTicketing.Infrastructure.Caching;

public sealed class RedisSearchCache(IConnectionMultiplexer redis) : ISearchCache
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task<IReadOnlyList<JourneyOption>?> GetAsync(JourneySearchRequest request, CancellationToken cancellationToken = default)
    {
        var value = await _db.StringGetAsync(Key(request));
        if (!value.HasValue)
            return null;

        return JsonSerializer.Deserialize<List<JourneyOption>>(value!) ?? [];
    }

    public Task SetAsync(JourneySearchRequest request, IReadOnlyList<JourneyOption> options, CancellationToken cancellationToken = default)
        => _db.StringSetAsync(Key(request), JsonSerializer.Serialize(options), TimeSpan.FromMinutes(30));

    private static RedisKey Key(JourneySearchRequest request)
        => $"search:{request.CityId}:{request.FromStopId}:{request.ToStopId}";
}
