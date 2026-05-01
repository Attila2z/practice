using MobilityTicketing.Application.Journeys;

namespace MobilityTicketing.Application.Abstractions.ReadModels;

public interface IJourneySearchReadStore
{
    Task<IReadOnlyList<JourneyOption>> SearchAsync(JourneySearchRequest request, CancellationToken cancellationToken = default);
    Task UpsertRouteAsync(string routeId, CancellationToken cancellationToken = default);
}
