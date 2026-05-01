using MobilityTicketing.Application.Abstractions.ReadModels;
using MobilityTicketing.Application.Journeys;
using MongoDB.Driver;

namespace MobilityTicketing.Infrastructure.Mongo;

public sealed class MongoJourneySearchReadStore : IJourneySearchReadStore
{
    private readonly IMongoCollection<JourneySearchDocument> _collection;

    public MongoJourneySearchReadStore(MongoDatabaseFactory factory)
    {
        _collection = factory.Create().GetCollection<JourneySearchDocument>("journey_search");
    }

    public async Task<IReadOnlyList<JourneyOption>> SearchAsync(JourneySearchRequest request, CancellationToken cancellationToken = default)
    {
        var docs = await _collection.Find(x =>
                x.CityId == request.CityId &&
                x.FromStopId == request.FromStopId &&
                x.ToStopId == request.ToStopId)
            .Limit(20)
            .ToListAsync(cancellationToken);

        return docs.SelectMany(doc => doc.Departures.Select(dep => new JourneyOption(
                doc.RouteId,
                doc.RouteName,
                doc.Mode,
                doc.FromStopId,
                doc.ToStopId,
                dep.DepartureUtc,
                dep.ArrivalUtc,
                dep.AvailableSeats,
                doc.Price,
                doc.Currency)))
            .Where(x => x.DepartureUtc >= request.DepartureAfterUtc)
            .OrderBy(x => x.DepartureUtc)
            .Take(20)
            .ToList();
    }

    public async Task UpsertRouteAsync(string routeId, CancellationToken cancellationToken = default)
    {
        await _collection.UpdateOneAsync(
            Builders<JourneySearchDocument>.Filter.Eq(x => x.RouteId, routeId),
            Builders<JourneySearchDocument>.Update.Set(x => x.RouteName, routeId),
            new UpdateOptions { IsUpsert = true },
            cancellationToken);
    }
}
