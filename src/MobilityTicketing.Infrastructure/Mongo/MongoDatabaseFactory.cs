using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace MobilityTicketing.Infrastructure.Mongo;

public sealed class MongoDatabaseFactory(IOptions<MongoOptions> options)
{
    public IMongoDatabase Create()
    {
        var client = new MongoClient(options.Value.ConnectionString);
        return client.GetDatabase(options.Value.DatabaseName);
    }
}
