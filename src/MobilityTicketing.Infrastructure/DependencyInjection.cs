using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MobilityTicketing.Application.Abstractions;
using MobilityTicketing.Application.Abstractions.Caching;
using MobilityTicketing.Application.Abstractions.Payments;
using MobilityTicketing.Application.Abstractions.ReadModels;
using MobilityTicketing.Application.Abstractions.Repositories;
using MobilityTicketing.Infrastructure.Caching;
using MobilityTicketing.Infrastructure.Events;
using MobilityTicketing.Infrastructure.Mongo;
using MobilityTicketing.Infrastructure.Payments;
using MobilityTicketing.Infrastructure.Postgres;
using StackExchange.Redis;

namespace MobilityTicketing.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<PostgresOptions>(configuration.GetSection("Postgres"));
        services.Configure<MongoOptions>(configuration.GetSection("Mongo"));
        services.Configure<RedisOptions>(configuration.GetSection("Redis"));

        services.AddSingleton<NpgsqlDataSourceFactory>();
        services.AddSingleton(sp => sp.GetRequiredService<NpgsqlDataSourceFactory>().Create());

        services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(configuration.GetSection("Redis")["ConnectionString"] ?? "localhost:6379"));
        services.AddSingleton<MongoDatabaseFactory>();

        services.AddScoped<ITicketRepository, PostgresTicketRepository>();
        services.AddScoped<ITripRepository, PostgresTripRepository>();
        services.AddScoped<IPaymentRepository, PostgresPaymentRepository>();
        services.AddScoped<IProductRepository, PostgresProductRepository>();
        services.AddScoped<IReportingRepository, PostgresReportingRepository>();
        services.AddScoped<IJourneySearchReadStore, MongoJourneySearchReadStore>();
        services.AddScoped<IAvailabilityCache, RedisAvailabilityCache>();
        services.AddScoped<ISearchCache, RedisSearchCache>();
        services.AddScoped<IPaymentGateway, DemoPaymentGateway>();
        services.AddSingleton<BackgroundQueueEventPublisher>();
        services.AddSingleton<IEventPublisher>(sp => sp.GetRequiredService<BackgroundQueueEventPublisher>());
        services.AddSingleton<IClock, SystemClock>();

        return services;
    }
}
