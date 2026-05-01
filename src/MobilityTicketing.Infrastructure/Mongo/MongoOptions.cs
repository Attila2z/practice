namespace MobilityTicketing.Infrastructure.Mongo;

public sealed class MongoOptions
{
    public string ConnectionString { get; set; } = "mongodb://localhost:27017";
    public string DatabaseName { get; set; } = "mobility_read_models";
}
