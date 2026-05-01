using MobilityTicketing.Application.Journeys;

namespace MobilityTicketing.Application.Abstractions.Caching;

public interface ISearchCache
{
    Task<IReadOnlyList<JourneyOption>?> GetAsync(JourneySearchRequest request, CancellationToken cancellationToken = default);
    Task SetAsync(JourneySearchRequest request, IReadOnlyList<JourneyOption> options, CancellationToken cancellationToken = default);
}
