using MobilityTicketing.Application.Abstractions.Caching;
using MobilityTicketing.Application.Abstractions.ReadModels;
using MobilityTicketing.Application.Journeys;

namespace MobilityTicketing.Application.Services;

public sealed class JourneySearchService(
    IJourneySearchReadStore readStore,
    ISearchCache cache)
{
    public async Task<IReadOnlyList<JourneyOption>> SearchAsync(JourneySearchRequest request, CancellationToken cancellationToken = default)
    {
        var cached = await cache.GetAsync(request, cancellationToken);
        if (cached is not null)
            return cached;

        var options = await readStore.SearchAsync(request, cancellationToken);
        await cache.SetAsync(request, options, cancellationToken);
        return options;
    }
}
